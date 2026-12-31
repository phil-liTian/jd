using System;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class DailyPartTimeModelTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllParams()
        {
            var param = new DailyPartTimeEntity();
            param.TimeBegin.ShouldBe(TimeSpan.Zero);
            param.TimeEnd.ShouldBe(TimeSpan.Zero);
        }
        
    }
}