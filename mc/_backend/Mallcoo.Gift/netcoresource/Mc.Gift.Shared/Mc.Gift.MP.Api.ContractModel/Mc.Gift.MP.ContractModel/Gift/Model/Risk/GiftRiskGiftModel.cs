namespace Mc.Gift.MP.ContractModel.Gift.Model.Risk
{
    public class GiftRiskGiftModel
    {
        public long GiftID { get; set; }
        public string GiftName { get; set; }
        public decimal? LossAmount { get; set; }
        public int Status { get; set; }
        public string GiftCategoryName { get; set; }
        public int? CouponCount { get; set; }
        public int PayType { get; set; }
        public string PayTypeName { get; set; }
        public double Bonus { get; set; }
        public double PayMoney { get; set; }
        public string StatusName { get; set; }
        public bool CanSelect { get; set; }
    }
}
