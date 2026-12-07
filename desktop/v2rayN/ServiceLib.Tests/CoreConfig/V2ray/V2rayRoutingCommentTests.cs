namespace ServiceLib.Tests.CoreConfig.V2ray;

public class V2rayRoutingCommentTests
{
    private static async Task<JsonNode> GenerateConfigAsync(string ruleSetJson)
    {
        var config = CoreConfigTestFactory.CreateConfig(ECoreType.Xray);
        CoreConfigTestFactory.BindAppManagerConfig(config);
        var node = CoreConfigTestFactory.CreateVmessNode(ECoreType.Xray);
        var context = CoreConfigTestFactory.CreateContext(config, node, ECoreType.Xray);
        context.RoutingItem.RuleSet = ruleSetJson;

        var result = new CoreConfigV2rayService(context).GenerateClientConfigContent();
        await result.Success.Should().BeTrue();
        return JsonNode.Parse(result.Data!.ToString()!)!;
    }

    private static JsonArray RoutingRules(JsonNode generatedConfig)
    {
        return generatedConfig["routing"]!["rules"]!.AsArray();
    }

    [Test]
    public async Task DomainComment_ShouldBeDroppedAndRuleKept()
    {
        var rules = new List<RulesItem>
        {
            new()
            {
                Id = "r1",
                OutboundTag = Global.ProxyTag,
                Domain = ["domain:example.com", "# hand-written note"],
            },
        };

        var generated = await GenerateConfigAsync(JsonUtils.Serialize(rules));
        var kept = RoutingRules(generated)
            .Where(rule => rule!["domain"] is JsonArray)
            .Select(rule => rule!["domain"]!.AsArray().Select(d => d!.GetValue<string>()).ToList())
            .ToList();

        await kept.Any(domains => domains.Count == 1 && domains[0] == "domain:example.com").Should().BeTrue();
        await kept.SelectMany(d => d).Any(d => d.StartsWith('#')).Should().BeFalse();
    }

    [Test]
    public async Task CommentOnlyRule_ShouldNotProduceEmptyDomainRule()
    {
        var rules = new List<RulesItem>
        {
            new()
            {
                Id = "r1",
                OutboundTag = Global.ProxyTag,
                Domain = ["# note only", "# another note"],
            },
        };

        var generated = await GenerateConfigAsync(JsonUtils.Serialize(rules));

        await RoutingRules(generated).Any(rule => rule!["domain"] is JsonArray { Count: 0 }).Should().BeFalse();
    }
}
