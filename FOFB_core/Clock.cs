using System;
using System.Threading.Tasks;

namespace FOFB_core;
public static class Clock
{
    private static int remainingSeconds, blockedSeconds, testSeconds, maxSeconds, testNumber;
    private static bool isRunning, isBlocked, isTesting;
    private const int defaultTime = 60;
    private const int incrementTime = 30;

    private static void ClockStart(int timeSeconds = defaultTime)
    {
        remainingSeconds = timeSeconds;
        if (isTesting)
        {
            remainingSeconds *= 3*testNumber;
            isTesting = false;
        }
        if (isRunning) return;
        LogsHandler.Write($"FAILBACK - Retrying to connect to main link in {remainingSeconds} seconds");
        Task.Run(Countdown);
    }

    public static void ClockAdd(int timeSeconds = incrementTime)
    {
        if (isRunning) {
            if (isBlocked) return;
            remainingSeconds += timeSeconds;
            if (remainingSeconds > maxSeconds) remainingSeconds = maxSeconds;
            LogsHandler.Write($"FAILBACK - Added time: {timeSeconds} seconds");
        }
        else
        {
            ClockStart();
        }
        Block(timeSeconds);


    }

    public static int GetRemainingTime()
    {
        return remainingSeconds;
    }

    private static void Countdown()
    {
        isRunning = true;

        while (remainingSeconds > 0)
        {
            Task.Delay(1000).Wait();
            remainingSeconds--;

            if (blockedSeconds > 0)
            {
                blockedSeconds--;
                if (blockedSeconds == 0) isBlocked = false;

            }
        }

        isRunning = false;
        Failback();
    }

    public static void ClockReset()
    {
        remainingSeconds = 0;
    }
    private static void Block(int timeSeconds)
    {
        int blockFor = timeSeconds / 3;
        isBlocked = true;
        blockedSeconds += blockFor;
    }

    private static void Failback()
    {
        NetworkManager.SwitchNetwork(1);
        AppConfig config = AppConfig.currentConfig;
        if (config.MlType == true && config.BlType == true) //if both links are wifi
        {
            testSeconds = defaultTime * 5;
            Task.Run(TestPeriod);
        }

    }

    private static void TestPeriod()
    {
        isTesting = true;
        testNumber += 1;
        if (testNumber > 5) testNumber = 5;
        while (testSeconds > 0)
        {
            Task.Delay(1000).Wait();
            testSeconds--;
            if (isRunning) return;
        }
        testNumber = 0;
        isTesting = false;

    }
}