// <copyright file="MyTask.cs" company="Alinafrolova05">
// Copyright (c) Alinafrolova05. All rights reserved.
// </copyright>

namespace ThreadPool;

/// <summary>
/// Class for task.
/// </summary>
/// <typeparam name="TResult"> Parametor.</typeparam>
public class MyTask<TResult> : IMyTask<TResult>
{
    private readonly Func<TResult> func;
    private TResult result;
    private bool isCompleted;
    private Exception? exception;

    /// <summary>
    /// Initializes a new instance of the <see cref="MyTask{TResult}"/> class.
    /// </summary>
    /// <param name="func">Parametor.</param>
    public MyTask(Func<TResult> func)
    {
        func = func ?? throw new ArgumentNullException(nameof(func));
        this.isCompleted = false;
    }

    /// <summary>
    /// Gets a value indicating whether returns true or false.
    /// </summary>
    public bool IsCompleted => this.isCompleted;

    /// <summary>
    /// Gets resalt.
    /// </summary>
    public TResult Result
    {
        get
        {
            if (!this.isCompleted)
            {
                try
                {
                    this.result = this.func();
                }
                catch (Exception ex)
                {
                    this.exception = new AggregateException("Error in func()", ex);
                }
                finally
                {
                    this.isCompleted = true;
                }
            }

            if (this.exception != null)
            {
                throw this.exception;
            }

            return this.result;
        }
    }

    /// <summary>
    /// Returns next task.
    /// </summary>
    /// <typeparam name="TNewResult"> Parametor of function.</typeparam>
    /// <param name="continuation"> Function. </param>
    /// <returns> Next function. </returns>
    /// <exception cref="ArgumentNullException"> Parametor. </exception>
    public IMyTask<TNewResult> ContinueWith<TNewResult>(Func<TResult, TNewResult> continuation)
    {
        if (continuation == null)
        {
            throw new ArgumentNullException(nameof(continuation));
        }

        TNewResult newResult = continuation(this.Result);
        return new MyTask<TNewResult>(() => newResult);
    }
}
