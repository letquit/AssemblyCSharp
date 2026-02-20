using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 示例类，演示闭包捕获变量的问题及解决方案
/// </summary>
public class Example2 : MonoBehaviour
{
    // List<Action> actions = new List<Action>();
    /// <summary>
    /// 存储闭包动作的列表
    /// </summary>
    readonly List<Closure<int>> actions = new List<Closure<int>>();

    /// <summary>
    /// Unity生命周期方法，在对象启用时调用一次
    /// </summary>
    private void Start()
    {
        // 循环创建三个闭包，演示变量捕获问题的解决方案
        for (int i = 0; i < 3; i++)
        {
            // actions.Add(() => Debug.Log(i));    // Captures 'i'
            
            // int temp = i;
            // actions.Add(() => Debug.Log(temp));
            
            // 使用Closure.Create创建闭包，避免变量捕获问题
            actions.Add(Closure<int>.Create(value => Debug.Log(value), i));
        }

        // 执行所有存储的闭包动作
        foreach (var action in actions)
        {
            // action();   // Prints: 3, 3, 3 -> 0, 1, 2
            action.Invoke();    // Prints: 0, 1, 2
        }
    }
}
