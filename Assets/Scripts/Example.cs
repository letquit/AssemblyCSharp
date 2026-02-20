using System;
using UnityEngine;

/// <summary>
/// 定义一个委托类型，用于表示接受两个整数参数并返回整数结果的操作
/// </summary>
/// <param name="a">第一个整数参数</param>
/// <param name="b">第二个整数参数</param>
/// <returns>操作结果的整数值</returns>
public delegate int Operation(int a, int b);

public class Example : MonoBehaviour
{
    Calculator calculator = new Calculator();

    private void Start()
    {
        // 创建Operation委托实例并绑定Add方法，然后添加Subtract方法到多播委托
        Operation op = calculator.Add;
        op += calculator.Subtract;

        // 创建Action委托用于打印整数值
        Action<int> print = x => Debug.Log(x);
        
        // Func委托绑定到计算器的Add方法
        Func<int, int, int> add = calculator.Add;
        
        // Predicate委托用于判断整数是否为正数
        Predicate<int> isPositive = x => x > 0;
        
        // 执行多播委托，将依次调用Add和Subtract方法
        int result = op(3, 4);
        Debug.Log(result);  // Output: 7 -> -1

        // 遍历多播委托中的所有方法并分别执行
        foreach (Delegate d in op.GetInvocationList())
        {
            try
            {
                Debug.Log($"{d.Method.Name} result: {d.DynamicInvoke(3, 4)}");
            }
            catch (Exception ex)
            {
                Debug.Log($"Exception in {d.Method.Name}: {ex.Message}");
            }
        }
    }
}

/// <summary>
/// 计算器类，提供基本的数学运算方法
/// </summary>
public class Calculator
{
    /// <summary>
    /// 执行两个整数的加法运算
    /// </summary>
    /// <param name="x">被加数</param>
    /// <param name="y">加数</param>
    /// <returns>两数相加的结果</returns>
    public int Add(int x, int y) => x + y;
    
    /// <summary>
    /// 执行两个整数的减法运算
    /// </summary>
    /// <param name="x">被减数</param>
    /// <param name="y">减数</param>
    /// <returns>两数相减的结果</returns>
    public int Subtract(int x, int y) => x - y;
}
