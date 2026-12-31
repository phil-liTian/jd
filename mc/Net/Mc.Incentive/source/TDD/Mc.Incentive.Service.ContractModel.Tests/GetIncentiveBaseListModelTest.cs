using System;
using Mc.Incentive.Service.ContractModel.DTO.V1.Rule;
using Shouldly;
using Xunit;

namespace Mc.Incentive.Service.ContractModel.Tests
{
    public class GetIncentiveBaseListModelTest
    {
        [Fact]
        public void Constructor_SetDefaultValue_ForAllFields()
        {
            var model = new GetIncentiveBaseListModel();
            model.ID.ShouldBe(0);
            model.Name.ShouldBeNullOrEmpty();
            model.IsOver.ShouldBeFalse();
            model.PictureOne.ShouldBeNullOrEmpty();
            model.PictureTow.ShouldBeNullOrEmpty();
            model.EnableBeginTime.ShouldBe(DateTime.MinValue);
            model.EnableEndTime.ShouldBe(DateTime.MinValue);
        }
    }
}