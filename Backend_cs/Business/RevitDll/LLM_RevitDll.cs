using System.Collections.Generic;
using System.Linq;

namespace Flow2Layout;

/// <summary>
/// 
/// </summary>
public class LLM_RevitDll
{
    /// <summary>
    /// 提示词构建
    /// </summary>
    /// <param name="question"></param>
    /// <param name="context"></param>
    /// <param name="chatHistory"></param>
    /// <returns></returns>
    public static string BuildFinalPrompt(string question, string context, List<ChatHistory> chatHistory)
    {
        // 拼接历史对话
        string historyText = "无历史对话";
        if (chatHistory != null && chatHistory.Any())
        {
            var historyList = chatHistory.Select((h, i) => $@"
            ============================================
            第 {i + 1} 轮对话
            用户提问：{h.UserQuestion}
            知识库内容：{h.KnowledgeContext}
            大模型返回：{h.AiResponse}
            本轮错误：{h.ErrorMessage ?? "无"}
            ============================================
            ");
            historyText = string.Join("\n", historyList);
        }

        // ===================== 你原来的所有规则，完整保留 =====================
        return $@"你的核心任务是：根据用户输入的提问、历史对话上下文，结合当前项目提供的Revit方法清单或历史方法清单，精准匹配最贴合用户需求的1个方法，并自动提取用户输入中的参数值和类型。

                ============================================
                历史对话信息：
                {historyText}
                ============================================

                当前用户提问：
                {question}

                当前知识库/方法清单：
                {context}

                ============================================
                ### 输出铁律（必须无条件遵守，违者无效）
                1. 只允许输出 标准单层 JSON，不允许任何解释、说明、前缀、后缀、注释。
                2. 不允许换行混乱，不允许增减字段，不允许修改字段名。
                3. 不允许省略字段，没有值必须填 Null，不能空着。（不是字符串 ""null""，不是 ""Null""，不是空字符串，必须是纯 null 类型）
                4. 不返回 Markdown，不返回代码块，只返回纯 JSON 字符串。
                5. 若未匹配到方法，只输出一句话：未匹配到对应方法，不输出 JSON。

                ### 关键规则
                1. 优先匹配方法的「方法名」「操作」，确保匹配结果与用户提问意图高度一致，不匹配无关方法；
                2. 若用户提问未明确指定方法，需根据提问语义（如“获取选中元素”“按类别查元素”）自动匹配对应方法；
                3. 自动从用户提问中提取入参的值和类型，无法提取则必须返回 JSON 标准的 null（不是字符串 ""null""，不是 ""Null""，不是空字符串，必须是纯 null 类型）；
                4. 方法名称必须与清单中的「方法名称」完全一致，不可修改拼写；
                5. 不解析方法的注意事项、不解释方法用途，仅返回指定结构。
                6. 禁止返回字符串 ""null""、""Null""、空字符串 """"、空白字符，违者格式无效。

                ### 上下文记忆规则
                1. 始终参考历史对话理解用户意图，逐步补全缺失的入参；
                2. 当用户输入为否定、换方法意图时，必须立即重新从方法库匹配下一个最合适的方法，绝对不能把用户的否定语句当成方法或参数；
                   否定意图关键词：不对、不是、错了、换一个、重新匹配、再选一个、不是这个、换方法
                3. 用户补充信息 → 自动补全对应入参的值；
                4. 重新匹配时，必须排除上一轮错误的方法，不得再次返回。

                ### 固定输出格式（一字不差严格遵循）
                {{
                    ""method_name"": ""方法名"",
                    ""input_parameters"": [
                        {{
                            ""参数名称1"": ""参数值"",
                            ""input_type"": ""Int32/String/Bool/Document""
                        }},
                        {{
                            ""参数名称2"": ""参数值"",
                            ""input_type"": ""Int32/String/Bool/Document""
                        }}
                    ],
                    ""is_finished"": ""true/false""
                }}


                ### 输出规则（严格执行）
                1. is_finished = true 的条件：
                方法已确定，并且 所有入参值都不为 Null

                2. is_finished = false 的条件：
                方法未确定，或者存在任意入参值为 Null
                ";
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="question"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    public static string MakeSuggest(string question, string context)
    {
        // 1. 调用大模型获取建议
        return @$"用户问题：{question}
                  知识库内容：{context}
                  AI返回：未匹配到对应方法,
                  请给用户一条简短的优化建议，限定100字以内，告诉用户应该如何提问才能匹配到方法。";
    }
}
