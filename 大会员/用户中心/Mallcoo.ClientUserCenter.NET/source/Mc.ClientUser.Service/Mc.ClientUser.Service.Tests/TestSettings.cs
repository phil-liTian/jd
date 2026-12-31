using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mc.ClientUser.Service.Tests;

/// <summary>
/// 测试环境配置（testsettings.json）。仅允许测试/开发环境，生产配置直接拒绝加载。
/// 加载后把键值桥接进 ConfigurationManager.AppSettings，供仓储等静态读取方使用。
/// </summary>
public static class TestSettings
{
    private static readonly HashSet<string> AllowedEnvironments = new(StringComparer.OrdinalIgnoreCase) { "test", "dev", "development" };

    private static readonly Lazy<JObject> Root = new(Load);

    public static string UserCenterServiceUrl => GetString("UserCenterServiceUrl");
    public static long TestMallId => long.Parse(GetString("TestMallId"));

    /// <summary>
    /// 把配置桥接进 ConfigurationManager.AppSettings（幂等）
    /// </summary>
    public static void ApplyToAppSettings()
    {
        foreach (var item in Root.Value.Properties())
        {
            if (item.Value.Type == JTokenType.Object || item.Value.Type == JTokenType.Array)
            {
                continue;
            }
            ConfigurationManager.AppSettings[item.Name] = item.Value.ToString();
        }
    }

    private static string GetString(string key)
    {
        var value = Root.Value[key]?.ToString();
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"testsettings.json 缺少配置项: {key}");
        }
        return value;
    }

    private static JObject Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "testsettings.json");
        if (!File.Exists(path))
        {
            throw new FileNotFoundException($"未找到测试配置文件: {path}", path);
        }

        var root = JObject.Parse(File.ReadAllText(path));

        var environment = root["Environment"]?.ToString();
        if (string.IsNullOrWhiteSpace(environment) || !AllowedEnvironments.Contains(environment))
        {
            throw new InvalidOperationException($"testsettings.json 的 Environment 只允许 test/dev，当前值: {environment}");
        }

        var environmentType = root["EnvironmentType"]?.ToString();
        if (environmentType != "0")
        {
            throw new InvalidOperationException($"testsettings.json 的 EnvironmentType 只允许 0（本地/测试），当前值: {environmentType}");
        }

        return root;
    }
}
