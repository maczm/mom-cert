var A = new[] { "aa", "bb" };           // 模板代码
var B = new[] { "大A", "大B" };          // 模板名称
var C = new[] { "一般", "强制" };        // 校验规则
var D = new[] { "1,2,3", "4,5,6" };    // 校验值
var E = new[] { "QH0091", "QA0039" };  // 校验字段

// rule → color
var colorMap = new System.Collections.Generic.Dictionary<string, string>
{
    { "强制", "#FF0000" },
    { "特殊", "#FF0000" },
    { "一般", "#FFA500" },
};

// ---- Part 1: 构造校验 JSON ----
var nameMap = new System.Collections.Generic.Dictionary<string, string>();
var dict = new System.Collections.Generic.Dictionary<string, object>();
for (int i = 0; i < A.Length; i++)
{
    nameMap[A[i]] = B[i];

    var valArr = D[i].Split(',');
    if (E[i] == "QH0091")
        valArr = new[] { valArr[0].Split('/')[0] };

    dict[A[i]] = new
    {
        rule  = C[i],
        value = valArr,
        field = E[i],
        color = ""
    };
}

string json = Newtonsoft.Json.JsonConvert.SerializeObject(dict);
System.Console.WriteLine(json);
// → {"aa":{"rule":"一般","value":["1","2","3"],"field":"QH0091","color":""},"bb":{"rule":"强制","value":["4","5","6"],"field":"QA0039","color":""}}


// ---- Part 2: 执行校验 ----
var obj1 = Newtonsoft.Json.Linq.JObject.Parse(json1);
var obj2 = Newtonsoft.Json.Linq.JObject.Parse(json2);
var err_msg = new System.Collections.Generic.List<string>();

// 若 json2 为嵌套结构 {"ZC":{...}}，取 ZC 对象校验
if (obj2["ZC"] is Newtonsoft.Json.Linq.JObject)
    obj2 = (Newtonsoft.Json.Linq.JObject)obj2["ZC"];

foreach (var prop in obj2)
{
    var key = prop.Key;
    if (obj1[key] == null) continue;

    var ruleToken = obj1[key]["rule"];
    var rule      = ruleToken != null ? ruleToken.ToString() : null;
    var valueArr  = obj1[key]["value"];
    var target    = prop.Value.ToString();
    var fieldToken = obj1[key]["field"];
    var field      = fieldToken != null ? fieldToken.ToString() : "";

    if (valueArr == null) continue;

    var originalTarget = target;

    // ---- field 预处理 ----
    var cmpArr = valueArr.Select(v => v.ToString()).ToArray();
    if (field == "QH0091")
    {
        target = target.Split('/')[0];
        cmpArr = new[] { cmpArr[0].Split('/')[0] };
        obj1[key]["value"] = new Newtonsoft.Json.Linq.JArray(cmpArr);
    }

    // ---- 比对 ----
    var found = false;
    foreach (var val in cmpArr)
    {
        if (field == "QA0039")
        {
            var t8 = target.Length >= 8 ? target.Substring(0, 8) : target;
            var v8 = val.Length    >= 8 ? val   .Substring(0, 8) : val;
            if (t8 == v8) { found = true; break; }
        }
        else if (rule == "特殊")
        {
            var len = val.Length > 8 ? 8 : val.Length;
            if (target.Length >= len && target.Substring(0, len) == val.Substring(0, len))
            { found = true; break; }
        }
        else
        {
            if (val == target) { found = true; break; }
        }
    }

    // ---- 校验不通过 → 赋值 color ----
    if (!found && colorMap.ContainsKey(rule))
    {
        obj1[key]["color"] = colorMap[rule];
        if (rule == "强制")
        {
            var name = nameMap.ContainsKey(key) ? nameMap[key] : key;
            err_msg.Add(string.Format("{0}({1}) 的值 {2} 不在公告值内，公告值：{3}", name, key, originalTarget, string.Join("、", cmpArr)));
        }
    }
}
