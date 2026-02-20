using System;
using UnityEngine;

/// <summary>
/// 表示一个带有上下文的闭包结构体，用于封装委托和上下文数据
/// </summary>
/// <typeparam name="TContext">上下文类型</typeparam>
public struct Closure<TContext>
{
    private Delegate del;
    private TContext context;

    /// <summary>
    /// 初始化新的Closure实例
    /// </summary>
    /// <param name="del">要封装的委托</param>
    /// <param name="context">上下文数据，默认为类型的默认值</param>
    public Closure(Delegate del, TContext context = default)
    {
        this.del = del;
        this.context = context;
    }

    /// <summary>
    /// 执行封装的委托
    /// 支持Action和Action&lt;TContext&gt;类型的委托
    /// </summary>
    public void Invoke()
    {
        // 检查并执行无参数的Action委托
        if (del is Action action)
        {
            action();
        }
        // 检查并执行带上下文参数的Action<TContext>委托
        else if (del is Action<TContext> actionWithContext)
        {
            actionWithContext(context);
        }
        else
        {
            throw new InvalidOperationException("Unsupported delegate type for Invoke.");
        }
    }

    /// <summary>
    /// 执行封装的委托并返回结果
    /// 支持Func&lt;TResult&gt;和Func&lt;TContext, TResult&gt;类型的委托
    /// </summary>
    /// <typeparam name="TResult">返回值类型</typeparam>
    /// <returns>委托执行的结果</returns>
    public TResult Invoke<TResult>()
    {
        // 检查并执行无参数的Func<TResult>委托
        if (del is Func<TResult> func)
        {
            return func();
        }
        // 检查并执行带上下文参数的Func<TContext, TResult>委托
        else if (del is Func<TContext, TResult> funcWithContext)
        {
            return funcWithContext(context);
        }
        else
        {
            throw new InvalidOperationException("Unsupported delegate type for Invoke<TResult>.");
        }
    }

    /// <summary>
    /// 创建一个封装Action委托的Closure实例
    /// </summary>
    /// <param name="action">要封装的Action委托</param>
    /// <returns>新的Closure实例</returns>
    public static Closure<TContext> Create(Action action) => new Closure<TContext>(action);

    /// <summary>
    /// 创建一个带上下文的Action闭包
    /// </summary>
    /// <param name="action">要封装的Action<TContext>委托</param>
    /// <param name="context">上下文数据</param>
    /// <returns>新的Closure实例</returns>
    public static Closure<TContext> Create(Action<TContext> action, TContext context) =>
        new Closure<TContext>(action, context);

    /// <summary>
    /// 创建一个无上下文的Func闭包
    /// </summary>
    /// <typeparam name="TResult">返回值类型</typeparam>
    /// <param name="func">要封装的Func<TResult>委托</param>
    /// <returns>新的Closure实例</returns>
    public static Closure<TContext> Create<TResult>(Func<TResult> func) => new Closure<TContext>(func);

    /// <summary>
    /// 创建一个带上下文的Func闭包
    /// </summary>
    /// <typeparam name="TResult">返回值类型</typeparam>
    /// <param name="func">要封装的Func<TContext, TResult>委托</param>
    /// <param name="context">上下文数据</param>
    /// <returns>新的Closure实例</returns>
    public static Closure<TContext> Create<TResult>(Func<TContext, TResult> func, TContext context) =>
        new Closure<TContext>(func, context);
}
