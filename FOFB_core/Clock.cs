using System;
using System.Threading;
using System.Threading.Tasks;

namespace FOFB_core;
public static class Clock
{
    private static readonly object _lock = new object();
    private static int remainingSeconds, blockedSeconds, testSeconds, testNumber;
    private static bool isRunning, isBlocked, isTesting;

    private static void ClockStart()
    {
        if (isRunning) return;
        remainingSeconds = AppConfig.currentConfig.ClockStartTime;
        if (isTesting)
        {
            remainingSeconds *= 3*testNumber;
            if (remainingSeconds > AppConfig.currentConfig.ClockMaxTime) remainingSeconds = AppConfig.currentConfig.ClockMaxTime;
            isTesting = false;
        }
        isRunning = true;
        LogsHandler.Write($"FAILBACK - Retrying to connect to main link in {remainingSeconds} seconds");
        Task.Run(Countdown);
    }

    public static void ClockAdd()
    {
        lock (_lock)
        { 
            if (isRunning) {
                if (isBlocked) return;
                remainingSeconds += AppConfig.currentConfig.ClockIncrementTime;
                if (remainingSeconds > AppConfig.currentConfig.ClockMaxTime) remainingSeconds = AppConfig.currentConfig.ClockMaxTime;
                LogsHandler.Write($"FAILBACK - Added time: {AppConfig.currentConfig.ClockIncrementTime} seconds");
                }
            else
            {
                ClockStart();
            }
            Block(AppConfig.currentConfig.ClockGlobalBlockTime);
        }
    }

    public static int GetRemainingTime()
    {
        return remainingSeconds;
    }


    private static async Task Countdown()
    {
        while (NetworkManager.State.running)
        {
            await Task.Delay(1000);

            lock (_lock)
            {
                if (remainingSeconds <= 0)
                {
                    isRunning = false;
                    break;
                }

                remainingSeconds--;

                if (remainingSeconds == 60)
                {
                    LogsHandler.Write($"FAILBACK - Retrying to connect to main link in {remainingSeconds} seconds", true);
                }

                if (blockedSeconds > 0)
                {
                    blockedSeconds--;
                    if (blockedSeconds == 0) isBlocked = false;
                }

                if (remainingSeconds <= 0)
                {
                    isRunning = false;
                    Failback();
                    break;
                }
            }
        }
        remainingSeconds = 0;
        blockedSeconds = 0;
        isRunning = false;
        isBlocked = false;
    }

    public static void ClockReset()
    {
        lock (_lock)
        {
            remainingSeconds = 0;
            isRunning = false;
            isBlocked = false;
            blockedSeconds = 0;
        }
    }
    private static void Block(int timeSeconds)
    {
        isBlocked = true;
        blockedSeconds = timeSeconds;
    }

    private static void Failback()
    {
        NetworkManager.SwitchNetwork(1);
        AppConfig config = AppConfig.currentConfig;
        if (config.MlType == true && config.BlType == true) //if both links are wifi
        {

            testSeconds = AppConfig.currentConfig.ClockStartTime * 3;
            Task.Run(TestPeriod);
            SocketServer.MLMonitorQ_delay.Clear();
            SocketServer.MLMonitorQ_connection.Clear();
}

    }


    private static async Task TestPeriod()
    {
        lock (_lock)
        {
            isTesting = true;
            testNumber += 1;
        }

        LogsHandler.Write($"FAILBACK - Started test period number {testNumber}");

        while (NetworkManager.State.running)
        {
            await Task.Delay(1000);
            lock (_lock)
            {
                if (!isTesting) return;
                testSeconds--;
                if (testSeconds <= 0)
                {
                    testNumber = 0;
                    isTesting = false;
                    return;
                }
            }
        }
        testNumber = 0;
        isTesting = false;
        testSeconds = 0;
    }
}