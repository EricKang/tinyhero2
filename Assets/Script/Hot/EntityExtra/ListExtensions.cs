 
using System.Collections.Generic; 
public static class ListExtensions
{
    /// <summary>
    /// 使用指定种子打乱List的顺序
    /// </summary>
    /// <typeparam name="T">List元素类型</typeparam>
    /// <param name="list">要打乱顺序的List</param>
    /// <param name="seed">随机种子</param>
    public static void Shuffle<T>(this List<T> list, int seed)
    {
        if (list == null || list.Count <= 1)
            return;

        var random = new System.Random(seed);

        // Fisher-Yates洗牌算法
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = random.Next(i + 1);

            // 交换元素
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    /// <summary>
    /// 使用指定种子打乱List的顺序并返回新的List（不修改原List）
    /// </summary>
    /// <typeparam name="T">List元素类型</typeparam>
    /// <param name="list">要打乱顺序的List</param>
    /// <param name="seed">随机种子</param>
    /// <returns>打乱顺序后的新List</returns>
    public static List<T> Shuffled<T>(this List<T> list, int seed)
    {
        if (list == null)
            return new List<T>();

        var shuffledList = new List<T>(list);
        shuffledList.Shuffle(seed);
        return shuffledList;
    }
}
