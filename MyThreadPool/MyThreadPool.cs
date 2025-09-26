// <copyright file="MyThreadPool.cs" company="Alinafrolova05">
// Copyright (c) Alinafrolova05. All rights reserved.
// </copyright>

namespace ThreadPool;

/// <summary>
/// Clas for ThreadPool.
/// </summary>
public class MyThreadPool
{
    internal static Queue<Action> Tasks = new();
    internal static readonly object Locker = new();
    private Worker[] workers;

    /// <summary>
    /// Initializes a new instance of the <see cref="MyThreadPool"/> class.
    /// Starts threads.
    /// </summary>
    /// <param name="n"> Count of threads. </param>
    public MyThreadPool(int n)
    {
        this.workers = new Worker[n];

        for (int i = 0; i < n; i++)
        {
            this.workers[i] = new Worker();
            this.workers[i].Start();
        }
    }

    /// <summary>
    /// Enqueues Task.
    /// </summary>
    /// <param name="task"> Action parametor.</param>
    public void EnqueueTask(Action task)
    {
        lock (Locker)
        {
            Tasks.Enqueue(task);
            Monitor.Pulse(Locker);
        }
    }

    /// <summary>
    /// Stops all threads.
    /// </summary>
    public void Shutdown()
    {
        foreach (var worker in this.workers)
        {
            worker.Stop();
        }
    }
}
