using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Shouldly;

namespace Mc.ClientUser.MP.WebSite.Tests.AliPay;

public class AliPayGradeTemplateEditScopeTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(30)]
    public void LegacyEditorStillAllowsCurrentMallNormalGradeTemplate(int version)
    {
        Allows(new() { ID = 9, MallID = 100, SNSType = SNSType.AliPay, CardVersion = version, MemberCardConfigID = 4 }).ShouldBeTrue();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void ProjectMappingCannotUseLegacyEditorEvenWithForgedGradeId(long gradeId)
    {
        Allows(new() { ID = 9, MallID = 100, SNSType = SNSType.AliPay, CardVersion = 31, MemberCardConfigID = gradeId }).ShouldBeFalse();
    }

    [Fact]
    public void DeletedWrongPlatformForeignMallWrongIdAndNonNormalGradeCannotBeWritten()
    {
        var valid = new MemberCardConfigSNS { ID = 9, MallID = 100, SNSType = SNSType.AliPay, CardVersion = 30, MemberCardConfigID = 4 };
        Allows(valid).ShouldBeTrue();
        foreach (var mutate in new Action<MemberCardConfigSNS>[]
        {
            t => t.IsDeleted = true, t => t.MallID = 200, t => t.ID = 10,
            t => t.SNSType = (SNSType)0, t => t.MemberCardConfigID = 0,
            t => t.MemberCardConfigID = 5, t => t.CardVersion = 31
        })
        {
            var copy = new MemberCardConfigSNS { ID = 9, MallID = 100, SNSType = SNSType.AliPay, CardVersion = 30, MemberCardConfigID = 4 };
            mutate(copy); Allows(copy).ShouldBeFalse();
        }
    }

    [Fact]
    public void MissingLegacyVersionAndDeletedFieldsAreCompatible()
    {
        var stored = new MemberCardConfigSNS { ID = 9, MallID = 100, SNSType = SNSType.AliPay, MemberCardConfigID = 4 }.ToBsonDocument();
        stored.Remove("CardVersion"); stored.Remove("IsDeleted");
        Matches(stored, Filter()).ShouldBeTrue();
        stored["CardVersion"] = 31;
        Matches(stored, Filter()).ShouldBeFalse();
    }

    private static bool Allows(MemberCardConfigSNS template) => Matches(template.ToBsonDocument(), Filter());
    private static BsonDocument Filter() => MemberCardConfigSNSRepo.AliPayGradeTemplateEditFilter(100, 9, new long[] { 4 })
        .Render(BsonSerializer.SerializerRegistry.GetSerializer<MemberCardConfigSNS>(), BsonSerializer.SerializerRegistry);
    private static bool Matches(BsonDocument document, BsonDocument filter)
    {
        foreach (var element in filter)
        {
            if (element.Name == "$and" || element.Name == "$or")
            {
                var parts = element.Value.AsBsonArray.Select(x => Matches(document, x.AsBsonDocument));
                if (!(element.Name == "$and" ? parts.All(x => x) : parts.Any(x => x))) return false;
                continue;
            }
            var exists = document.TryGetValue(element.Name, out var actual);
            var expected = element.Value;
            if (!expected.IsBsonDocument) { if (!exists || actual.CompareTo(expected) != 0) return false; continue; }
            foreach (var op in expected.AsBsonDocument)
            {
                var matches = op.Name switch
                {
                    "$exists" => exists == op.Value.AsBoolean,
                    "$in" => exists && op.Value.AsBsonArray.Any(x => actual.CompareTo(x) == 0),
                    "$gt" => exists && actual.CompareTo(op.Value) > 0,
                    _ => throw new NotSupportedException(op.Name)
                };
                if (!matches) return false;
            }
        }
        return true;
    }
}
