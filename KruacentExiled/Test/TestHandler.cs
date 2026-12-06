using Exiled.API.Extensions;
using Exiled.API.Features;
using InventorySystem.Items.Firearms.Modules.Scp127;
using KE.Utils.API;
using KE.Utils.API.Features;
using KruacentExiled.Test.Attributes;
using MEC;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine.Assertions;

namespace KruacentExiled.Test
{
    public class TestHandler
    {
        /// <summary>
        /// Starts all of the tests with the calling assembly
        /// </summary>
        public void Start()
        {
            StartUnitTest();
            StartInGameTest();
        }

        public void StartUnitTest()
        {
            Assembly assembly = Assembly.GetCallingAssembly();
            UnitTest(assembly);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="filter">The name of class to test</param>
        public void StartInGameTest(string filter = null)
        {
            Assembly assembly = Assembly.GetCallingAssembly();
            handle = Timing.RunCoroutine(InGame(assembly, filter));
            
        }


        private CoroutineHandle handle;

        public bool TestRunning
        {
            get
            {
                return Timing.IsRunning(handle);
            }
        }


        private IEnumerator<float> InGame(Assembly assembly,string filter)
        {
            int count = 0;
            int countSuccess = 0;

            foreach(Player player in Player.Enumerable)
            {
                player.Role.Set(PlayerRoles.RoleTypeId.Overwatch);
            }

            yield return Timing.WaitForSeconds(1);
            IdleMode.IdleModeEnabled = false;
            bool wasLocked = Round.IsLocked;
            Round.IsLocked = true;

            Respawn.PauseWaves();
            Round.Start();

            yield return Timing.WaitForSeconds(1);

            foreach (Type type in assembly.GetTypes())
            {
                if (!type.IsDefined(typeof(TestClassAttribute), true))
                    continue;

                if (type.IsAbstract)
                    continue;

                if (!string.IsNullOrWhiteSpace(filter) && type.Name != filter)
                {
                    KELog.Debug($"type.Name != filter ; {type.Name} {filter}");
                    continue;
                }

                object instance = Activator.CreateInstance(type);

                MethodInfo[] methods = type.GetMethods(
                    BindingFlags.Public | BindingFlags.Instance
                );

                MethodInfo onEndMethod = null;
                MethodInfo setupMethod = null;


                foreach(MethodInfo method in methods)
                {
                    if (method.IsDefined(typeof(OnEndAttribute), true))
                    {
                        onEndMethod = method;
                    }
                    if (method.IsDefined(typeof(SetupAttribute), true))
                    {
                        setupMethod = method;
                    }
                }





                foreach (MethodInfo method in methods)
                {
                    if (method.IsDefined(typeof(InGameTestAttribute), true))
                    {
                        count++;

                        setupMethod?.Invoke(instance, null);




                        float timeout = 60;
                        DateTime deadline = DateTime.UtcNow.AddSeconds(timeout);
                        Exception error = null;
                        IEnumerator<float> steps = null;

                        try
                        {
                            LogExecuting(method.Name);
                            steps = method.Invoke(instance, null) as IEnumerator<float>;
                        }
                        catch (TargetInvocationException e)
                        {
                            error = e.InnerException ?? e;
                        }
                        catch (Exception e)
                        {
                            error = e;
                        }

                        while(steps != null && error == null)
                        {
                            if (DateTime.UtcNow > deadline)
                            {
                                error = new TimeoutException($"timed out : {timeout}s");
                                break;
                            }


                            bool hasNext;
                            try
                            {
                                hasNext = steps.MoveNext();
                            }
                            catch (Exception e)
                            {
                                error = e;
                                break;
                            }

                            if (!hasNext)
                            {
                                break;
                            }

                            yield return steps.Current;
                        }

                        onEndMethod?.Invoke(instance, null);


                        if (error == null)
                        {
                            LogSuccess();
                            countSuccess++;
                        }
                        else
                        {
                            LogFail(error.ToString());
                        }
                    }

                }
            }



            Log.SendRaw($"Test passed : {countSuccess}/{count}", ConsoleColor.DarkGreen);
            int testFailed = count - countSuccess;
            if (testFailed > 0)
            {
                Log.SendRaw($"Test failed : {testFailed}/{count}", ConsoleColor.DarkRed);
            }

            Respawn.ResumeWaves();
            Round.IsLocked = wasLocked;
            yield return 0;
        }



        private void UnitTest(Assembly assembly)
        {
            int count = 0;
            int countSuccess = 0;
            foreach (Type type in assembly.GetTypes())
            {
                if (!type.IsDefined(typeof(TestClassAttribute), true))
                    continue;

                if (type.IsAbstract)
                    continue;

                object instance = Activator.CreateInstance(type);

                MethodInfo[] methods = type.GetMethods(
                    BindingFlags.Public | BindingFlags.Instance
                );

                foreach (MethodInfo method in methods)
                {
                    if (method.IsDefined(typeof(TestMethodAttribute), true))
                    {
                        count++;
                        if (ExecuteTest(instance, method, null))
                        {
                            countSuccess++;
                        }
                        continue;
                    }

                    TestCaseAttribute[] testCases =
                        method.GetCustomAttributes(typeof(TestCaseAttribute), true)
                            .Cast<TestCaseAttribute>()
                            .ToArray();

                    foreach (TestCaseAttribute testCase in testCases)
                    {
                        count++;
                        if (ExecuteTest(instance, method, testCase.Arguments))
                        {
                            countSuccess++;
                        }
                    }
                }
            }
            Log.SendRaw($"Test passed : {countSuccess}/{count}", ConsoleColor.DarkGreen);
            int testFailed = count - countSuccess;
            if (testFailed > 0)
            {
                Log.SendRaw($"Test failed : {testFailed}/{count}", ConsoleColor.DarkRed);
            }

        }


        private bool ExecuteTest(object instance, MethodInfo method, object[] arguments)
        {
            Stopwatch stopwatch = new Stopwatch();
            bool result = false;
            try
            {
                LogExecuting(method.Name);
                stopwatch.Start();
                method.Invoke(instance, arguments ?? Array.Empty<object>());
                stopwatch.Stop();
                LogSuccess();
                result = true;
            }
            catch (TargetInvocationException ex)
            {
                stopwatch.Stop();
                Exception exception = ex.InnerException ?? ex;
                if (exception is AssertionException)
                {
                    LogFail(exception.Message);
                }
                else
                {
                    LogFail($"Unexpected exception: {exception}");
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                LogFail($"Runner error: {ex}");
            }
            finally
            {
                if (stopwatch.IsRunning)
                {
                    stopwatch.Stop();
                }

                Log.SendRaw($"Time: {stopwatch.Elapsed.TotalMilliseconds:F2}ms", ConsoleColor.White);
                
            }
            
            return result;
        }


        private void LogFail(string messageIfFailed)
        {
            Log.SendRaw("Assertion failed : " + messageIfFailed, ConsoleColor.DarkRed);
        }


        private void LogSuccess()
        {
            Log.SendRaw("Success", ConsoleColor.DarkGreen);
        }

        private void LogExecuting(string name)
        {
            Log.SendRaw($"Executing: {name}", ConsoleColor.White);
        }

    }
}
