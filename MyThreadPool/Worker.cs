// <copyright file="Worker.cs" company="Alinafrolova05"
// Copyright (c) Alinafrolova05. All rights reserved.
// </copyright>

namespace ThreadPool;

/// <summary>
/// The claass for thread.
/// </summary>
public class Worker
{
    private Thread thread;
    private bool stopped = false;

    /// <summary>
    /// Starts the thread.
    /// </summary>
    public void Start()
    {
        this.thread = new Thread(this.Work);
        this.thread.Start();
    }

    /// <summary>
    /// Stops the thread.
    /// </summary>
    public void Stop()
    {
        lock (MyThreadPool.Locker)
        {
            this.stopped = true;
            Monitor.PulseAll(MyThreadPool.Locker);
        }

        this.thread.Join();
    }

    private void Work()
    {
        while (true)
        {
            Action? task = null;

            lock (MyThreadPool.Locker)
            {
                while (MyThreadPool.Tasks.Count == 0 && !this.stopped)
                {
                    Monitor.Wait(MyThreadPool.Locker);
                }

                if (this.stopped)
                {
                    return;
                }

                task = MyThreadPool.Tasks.Dequeue();
            }

            try
            {
                task();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
