using System.Collections.Generic;
using System.Linq;
using TPFun_Excel;

namespace Flow2Layout;

/// <summary>
/// 设备表中的部分行表示的设备
/// </summary>
public class EquipDataGroup
{
    /// <summary>
    /// 单元格集合
    /// </summary>
    public List<Cell> Cells { get; set; }

    /// <summary>
    /// 将Cell列表按行分组
    /// 分组规则：按Row排序，当遇到新Row且该Row的第一列(Col==1)内容非空时，开启新分组
    /// </summary>
    public static List<List<Cell>> GroupCells(List<Cell> cells)
    {
        if (cells == null || cells.Count == 0)
        {
            return new List<List<Cell>>();
        }

        // 先按Row排序，同一Row内按Col排序（保证第一列在前面）
        var sortedCells = cells
            .OrderBy(c => c.Row)
            .ThenBy(c => c.Col)
            .ToList();

        var result = new List<List<Cell>>();
        var currentGroup = new List<Cell>();
        int? currentRow = null;

        foreach (var cell in sortedCells)
        {
            // 如果是新行
            if (cell.Row != currentRow)
            {
                // 检查是否需要开启新分组（第一列且内容非空）
                if (cell.Col == 1 && !string.IsNullOrEmpty(cell.Content))
                {
                    // 保存当前分组（如果有数据）
                    if (currentGroup.Count > 0)
                    {
                        result.Add(currentGroup);
                    }
                    // 开启新分组
                    currentGroup = new List<Cell>();
                }

                currentRow = cell.Row;
            }

            // 将当前Cell加入分组
            currentGroup.Add(cell);
        }

        // 添加最后一个分组
        if (currentGroup.Count > 0)
        {
            result.Add(currentGroup);
        }

        return result;
    }
}
