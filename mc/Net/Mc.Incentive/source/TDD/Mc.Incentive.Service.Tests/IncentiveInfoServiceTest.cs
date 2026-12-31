using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Mc.Incentive.Entity;
using Mc.Incentive.Service.Code;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Mc.Incentive.Service.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.Tests
{
    public class IncentiveInfoServiceTest
    {
        [Fact]
        public void Instance_HasValue_WhenUsed()
        {
            var service = IncentiveInfoService.Instance;
            service.ShouldNotBeNull();
            service.GetType().ShouldBe(typeof(IncentiveInfoService));
            service.GetHashCode().ShouldBe(IncentiveInfoService.Instance.GetHashCode());
        }

        [Fact]
        public async Task GetIncentiveBaseListAsync_GetDefaultValues_WhenIncentiveBaseRuleIsNull()
        {
            List<IncentiveBaseRule> rules = null;
            var result = await IncentiveInfoService.Instance.GetIncentiveBaseListAsync(rules, new GetIncentiveBaseListParam());
            result.ShouldNotBeNull();
            result.Code.ShouldBe(ServiceCode.Success);
            result.Data.ShouldBeNull();
        }

        [Fact]
        public async Task GetIncentiveBaseListAsync_GetResponseOnlyOneData_WhenIncentiveBaseRuleHasOne()
        {
            var rules = new List<IncentiveBaseRule>()
            {
                new IncentiveBaseRule()
            };
            var result = await IncentiveInfoService.Instance.GetIncentiveBaseListAsync(rules, new GetIncentiveBaseListParam());
            result.ShouldNotBeNull();
            result.Code.ShouldBe(ServiceCode.Success);
            result.Data.ShouldNotBeNull();
            result.Data.Count.ShouldBe(1);
        }

        [Fact]
        public async Task GetIncentiveBaseListAsync_GetIsOverIsTrue_WhenEnableEndTimeBeforeNow()
        {
            var rules = new List<IncentiveBaseRule>()
            {
                new IncentiveBaseRule()
                {
                    EnableEndTime = DateTime.Now.AddMinutes(-1)
                }
            };
            var result = await IncentiveInfoService.Instance.GetIncentiveBaseListAsync(rules, new GetIncentiveBaseListParam());
            result.ShouldNotBeNull();
            result.Code.ShouldBe(ServiceCode.Success);
            result.Data.ShouldNotBeNull();
            result.Data.Count.ShouldBe(1);

            var first = result.Data.FirstOrDefault();
            first.ShouldNotBeNull();
            first.IsOver.ShouldBeTrue();
        }

        [Fact]
        public void GetIncentiveBaseInfoByIDAsync_GetDefauleValues_WhenGetEmptyIncentiveBaseRuleResult()
        {
            // TODO: Add UnitTest
        }
    }
}