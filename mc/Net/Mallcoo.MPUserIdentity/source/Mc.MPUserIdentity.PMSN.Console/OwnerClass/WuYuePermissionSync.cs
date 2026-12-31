using Mc.MPUserIdentity.Enum;
using Mc.MPUserIdentity.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mc.MPUserIdentity.PMSN.SysConsole.OwnerClass
{
    public class WuYuePermissionSync
    {
        private RoleRepo roleRep
        {
            get { return RepositoryContainer.Resolve<RoleRepo>(); }
        }
        private MPUserRepo userRepo
        {
            get { return RepositoryContainer.Resolve<MPUserRepo>(); }
        }


        #region GetInstance
        private static readonly Lazy<WuYuePermissionSync> _lazy = new Lazy<WuYuePermissionSync>(() => { return new WuYuePermissionSync(); });
        public static WuYuePermissionSync GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private WuYuePermissionSync() { }
        #endregion

        public void SyncPermission()
        {
            System.Console.WriteLine("开始同步吾悦角色权限");
            var roleNames = new string[] { "商场管理员", "财务经理", "客服", "会员对接", "物业", "猫管家核销", "行政", "楼层运营" };
            //商场管理员
            long[] shangguan = new long[] { 4938, 4939, 4940, 4941, 4942, 4943, 4944, 4945, 4946, 4947, 4948, 4949, 4950, 4951, 4952, 4953, 4954, 4955, 4956, 4957, 4958, 4959, 4960, 4961, 4962, 4963, 4964, 4965, 4966, 4968, 4969, 4970, 4971, 4972, 4974, 4975, 4976, 4977, 4978, 4979, 4981, 4982, 4983, 4984, 4985, 4986, 4987, 4988, 4989, 4990, 4991, 4992, 4993, 4994, 4995, 4996, 4997, 4998, 4999, 5000, 5001, 5002, 5003, 5004, 5005 };
            //财务经理
            long[] caiwu = new long[] { 3187, 3173, 3188, 3189, 3190, 3191, 3193, 3194, 3195, 3196, 3197, 3198, 3199, 3200, 3201, 3202, 3203, 3204, 3205, 3206, 3207, 3208, 3210, 3211, 3212, 3213, 3214, 3215, 3216, 3217, 3218, 3356, 3357, 3358, 3360, 3361, 3362, 3363, 3364, 3365, 3366, 3367, 3617, 4149, 4154, 4159, 4164, 4169, 4175, 4180, 4185, 4190, 4195, 4200, 4205, 4210, 4215, 4222, 4227, 4235, 4240, 4245, 4250, 4255, 4781 };
            //客服
            long[] kefu = new long[] { 3219, 3174, 3220, 3221, 3222, 3223, 3224, 3225, 3226, 3227, 3228, 3229, 3230, 3231, 3232, 3233, 3234, 3235, 3236, 3237, 3238, 3239, 3240, 3241, 3242, 3243, 3244, 3245, 3246, 3247, 3248, 3369, 3370, 3371, 3372, 3373, 3374, 3375, 3376, 3377, 3378, 3379, 3618, 4150, 4155, 4160, 4165, 4170, 4176, 4181, 4186, 4191, 4196, 4201, 4206, 4211, 4216, 4223, 4228, 4236, 4241, 4246, 4251, 4257, 4782 };
            //会员对接
            long[] huiyuanduijie = new long[] { 3249, 3168, 3250, 3251, 3252, 3253, 3254, 3255, 3256, 3257, 3258, 3259, 3260, 3261, 3262, 3263, 3264, 3265, 3266, 3267, 3268, 3269, 3270, 3271, 3272, 3273, 3274, 3275, 3276, 3277, 3278, 3380, 3381, 3382, 3383, 3384, 3385, 3386, 3387, 3388, 3389, 3390, 3619, 4009, 4151, 4156, 4161, 4166, 4171, 4177, 4182, 4187, 4192, 4197, 4202, 4207, 4212, 4217, 4224, 4229, 4237, 4242, 4247, 4252, 4258, 4783 };
            //物业
            long[] wuye = new long[] { 3394, 3330, 3399, 3400, 3401, 3402, 3403, 3404, 3405, 3406, 3407, 3408, 3409, 3411, 3412, 3413, 3414, 3415, 3416, 3418, 3419, 3420, 3421, 3422, 3424, 3425, 3426, 3427, 3428, 3431, 3432, 3433, 3434, 3435, 3436, 3437, 3438, 3439, 3440, 3441, 3442, 3443, 3620, 4153, 4158, 4163, 4168, 4174, 4179, 4184, 4189, 4194, 4199, 4204, 4209, 4214, 4220, 4226, 4231, 4239, 4244, 4249, 4254, 4260, 4785 };
            //猫管家核销
            long[] maoguanjiahexiao = new long[] { 3899, 3159, 3711, 3900, 3901, 3902, 3903, 3904, 3905, 3906, 3907, 3908, 3909, 3910, 3911, 3912, 3913, 3914, 3915, 3916, 3917, 3918, 3919, 3920, 3921, 3922, 3923, 3924, 3925, 3926, 3927, 3928, 3929, 3930, 3931, 3932, 3933, 3934, 3935, 3936, 3937, 3938, 3939, 3940, 3990, 4152, 4157, 4162, 4167, 4173, 4178, 4183, 4188, 4193, 4198, 4203, 4208, 4213, 4219, 4225, 4230, 4238, 4243, 4248, 4253, 4259 };
            //行政
            long[] xingzheng = new long[] { 4326, 4233, 4261, 4262, 4263, 4264, 4265, 4266, 4267, 4268, 4269, 4270, 4271, 4272, 4273, 4274, 4275, 4276, 4277, 4278, 4279, 4280, 4281, 4282, 4283, 4284, 4287, 4288, 4289, 4290, 4291, 4292, 4293, 4294, 4295, 4296, 4297, 4298, 4299, 4300, 4301, 4302, 4303, 4304, 4305, 4306, 4307, 4308, 4309, 4311, 4312, 4313, 4314, 4315, 4316, 4317, 4318, 4319, 4320, 4321, 4322, 4323, 4324, 4325, 4786 };
            //楼层运营
            long[] loucengyunying = new long[] { 4503, 4504, 4505, 4506, 4508, 4509, 4511, 4512, 4513, 4515, 4516, 4517, 4518, 4519, 4520, 4521, 4522, 4523, 4524, 4525, 4526, 4527, 4528, 4529, 4530, 4531, 4532, 4533, 4534, 4535, 4536, 4537, 4538, 4539, 4540, 4541, 4542, 4543, 4544, 4545, 4546, 4547, 4548, 4549, 4550, 4551, 4552, 4553, 4554, 4555, 4556, 4557, 4558, 4559, 4560, 4561, 4562, 4563, 4564, 4565, 4566, 4567, 4568, 4569, 4787 };

            //把所有角色放在一起
            var SyncRoles = new long[][] { shangguan, caiwu, kefu, huiyuanduijie, wuye, maoguanjiahexiao, xingzheng, loucengyunying };
            for (int i = 0; i < SyncRoles.Length; i++)
            {
                var roleIds = SyncRoles[i];
                try
                {
                    var firsrRoleId = roleIds[0];
                    var role = roleRep.Get(firsrRoleId);
                    BatchUpdate(roleIds, role.PermissionIDList);
                    System.Console.WriteLine(roleNames[i] + "同步成功");
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine("同步" + roleNames[i] + "数据时出错：" + ex.Message);
                    continue;
                }
            }
            System.Console.WriteLine("程序结束。。。");
        }

        private void BatchUpdate(long[] roleIds, List<long> permissionIds)
        {
            var filter = RoleRepo.Filter.Where(x => roleIds.Contains(x.ID));
            var update = RoleRepo.Update.Set(x => x.PermissionIDList, permissionIds);
            roleRep.UpdateMany(filter, update);
        }

        /// <summary>
        /// 为吾悦的用户增加角色操作
        /// </summary>
        public void UserAddRole()
        {
            var TestMallID = new long[] { 11469 };

            var WuyueMallID = new long[] { 11469, 11401, 11381, 11379, 11377, 11375, 11372, 11371, 11369, 11367,
                11365, 11362, 11361, 11359, 11357, 11355, 11353, 11351, 11349, 11347, 11345, 11343, 11341, 11339, 11337,
                11335, 11333, 11330, 11329, 11327, 11325, 11323, 11321, 11319, 11317, 11315, 11313, 11311, 11106, 11003,
                11000, 10997, 10995, 10993, 10991, 10989, 10987, 10985, 10983, 10981, 10979, 10977, 10975, 10973, 10971,
                10969, 10967, 10965, 10963, 10961, 10917, 10866, 10817, 10815, 10813, 10811, 10809, 10807, 10805, 10803,
                10801, 10799, 10797, 10760, 10754, 10752, 10741, 10739, 10737, 10735, 10733, 10710, 10708, 10706, 10704,
                10702, 10700, 10698, 10696, 10694, 10692, 10690, 10687, 10685, 10683, 10681, 10679, 10675, 10673, 10658,
                10656, 10654, 10653};

            var UserTypes = new CMSUserType[] { CMSUserType.MallUser, CMSUserType.ShopUser };

            var oldRoleId1 = 698;
            var newRoleID1 = 6121;

            var oldRoleId2 = 1821;
            var newRoleId2 = 6122;

            Console.WriteLine("输入“1”刷新11469商场数据进行测试，输入9999刷新吾悦所有商场!");
            var result = Console.ReadLine();

            var filter = MPUserRepo.Filter.In(x => x.IdentityType, UserTypes);
            if (result == "9999")
            {
                filter = filter & MPUserRepo.Filter.AnyIn(x => x.MallIDList, WuyueMallID);
                Console.WriteLine("查询条件组装完毕，当前进行吾悦所有商场刷新！按任意键开始。。。");
                Console.ReadKey();
            }
            else
            {
                filter = filter & MPUserRepo.Filter.AnyIn(x => x.MallIDList, TestMallID);
                Console.WriteLine("查询条件组装完毕，当前进行11469商场刷新！");
            }



            Console.WriteLine("开始为用户替换角色698=》1821");
            var filter1 = filter & MPUserRepo.Filter.AnyEq(x => x.RoleIDList, oldRoleId1);
            var count1 = userRepo.Count(filter1);
            Console.WriteLine("当前共有{0}条用户数据需要刷新，按任意键确认操作！", count1);
            Console.ReadKey();
            var update11 = MPUserRepo.Update.AddToSet(x => x.RoleIDList, newRoleID1);
            userRepo.UpdateMany(filter1, update11);
            var update12 = MPUserRepo.Update.Pull(x => x.RoleIDList, oldRoleId1);
            userRepo.UpdateMany(filter1, update12);
            Console.WriteLine("成功!");

            Console.WriteLine("============================================================================================");

            Console.WriteLine("开始为用户替换角色1821=》6122");
            var filter2 = filter & MPUserRepo.Filter.AnyEq(x => x.RoleIDList, oldRoleId2);
            var count2 = userRepo.Count(filter2);
            Console.WriteLine("当前共有{0}条用户数据需要刷新，按任意键确认操作！", count2);
            Console.ReadKey();
            var update21 = MPUserRepo.Update.AddToSet(x => x.RoleIDList, newRoleId2);
            userRepo.UpdateMany(filter2, update21);
            var update22 = MPUserRepo.Update.Pull(x => x.RoleIDList, oldRoleId2);
            userRepo.UpdateMany(filter2, update22);
            Console.WriteLine("成功!");


            Console.WriteLine("程序执行完毕，快跑路吧！");

        }
    }
}