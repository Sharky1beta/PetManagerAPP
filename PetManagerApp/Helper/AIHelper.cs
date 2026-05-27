using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PetManagerApp
{
    public class AIHelper
    {
        // API Key（需自行申请）
        private static readonly string apiKey = "sk-83393587e73440c68a9fe8de343215e5";

        // DeepSeek 接口地址
        private static readonly string apiUrl = "https://api.deepseek.com/chat/completions";

        // 发送问题并获取 AI 回复
        public static async Task<string> GetAIResponse(string prompt)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    // 设置请求头
                    client.DefaultRequestHeaders.Add("Authorization", "Bearer " + apiKey);

                    // 构造请求内容
                    var requestBody = new
                    {
                        model = "deepseek-chat",
                        messages = new[]
                        {
                            new
                            {
                                role = "system",
                                content = "你是一个拥有20年经验的顶级兽医和宠物营养师。你的回答需要专业、温暖、且排版清晰。"
                            },
                            new
                            {
                                role = "user",
                                content = prompt
                            }
                        },
                        temperature = 0.7
                    };

                    // 转换为 JSON 并发送请求
                    string jsonBody = JsonConvert.SerializeObject(requestBody);
                    HttpContent content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string responseString = await response.Content.ReadAsStringAsync();

                    // 解析返回结果
                    JObject jsonObj = JObject.Parse(responseString);

                    // 接口报错处理
                    if (jsonObj["error"] != null)
                    {
                        return "调用失败：" + jsonObj["error"]["message"].ToString();
                    }

                    // 成功获取回复内容
                    if (jsonObj["choices"] != null && jsonObj["choices"].HasValues)
                    {
                        string aiReply = jsonObj["choices"][0]["message"]["content"].ToString();
                        return aiReply;
                    }

                    // 未知返回格式
                    return "未知返回格式：" + responseString;
                }
            }
            catch (Exception ex)
            {
                return "调用 AI 失败，请检查网络或 API Key：" + ex.Message;
            }
        }
    }
}