// <copyright file="IMyTask.cs" company="Alinafrolova05">
// Copyright (c) Alinafrolova05. All rights reserved.
// </copyright>

namespace ThreadPool;

/// <summary>
/// Interface for task.
/// </summary>
/// <typeparam name="TResult"> Parametor. </typeparam>
public interface IMyTask<TResult>
{
    /// <summary>
    /// Gets a value indicating whether return true or false.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Gets result.
    /// </summary>
    TResult Result { get; }

    /// <summary>
    /// Returns next task.
    /// </summary>
    /// <typeparam name="TNewResult"> Parametor of fuction. </typeparam>
    /// <param name="continuation"> Parametor. </param>
    /// <returns> Next task.</returns>
    IMyTask<TNewResult> ContinueWith<TNewResult>(Func<TResult, TNewResult> continuation);
}
