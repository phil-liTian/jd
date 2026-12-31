using System.Net;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Repository;
using MyTested.AspNetCore.Mvc;
using MyTested.AspNetCore.Mvc.Builders.Contracts.Controllers;

namespace Mc.ClientUser.MP.WebSite.Tests.Controllers
{
    public class MemberControllerTest
    {
        private readonly IControllerBuilder<MemberController> _controller;

        public MemberControllerTest()
        {
            _controller = MyController<MemberController>.Instance();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("http://oss-t.mallcoo.cn/bigfiles/72h250cc-7493-4756-a6d3-20d48994a178.zip")]
        public void DownLoadOSSFile_ShouldExcepted(string url)
        {
            // Arrange

            // Act
            var result = _controller.Calling(x => x.DownLoadOSSFile(url));

            // Assert
            result.ShouldReturnEmpty();
        }

    }
}
