using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;
using T2ACore;

namespace Flow2Layout;

/// <summary>
/// 发消息的
/// </summary>
public class MessageHelper
{
    /// <summary>
    /// 安全发送消息
    /// </summary>
    /// <param name="account"></param>
    /// <param name="msgContent"></param>
    /// <param name="msgHub"></param>
    /// <returns></returns>
    public static async Task SafeSendMsg(string account,
        string msgContent, IHubContext<MessageHub> msgHub)
    {
#if DEBUG
        if (string.IsNullOrEmpty(account))
        {
            account = "1713";
        }
#endif

        if (!string.IsNullOrEmpty(account) && msgHub != null)
        {
            var group = msgHub.Clients.Group(account);
            if (group != null)
            {
                await group.SendAsync("ReceiveSelfMessage", msgContent);
                FunConsole.Log(msgContent, ConsoleColor.Cyan);
            }
        }
    }
}
