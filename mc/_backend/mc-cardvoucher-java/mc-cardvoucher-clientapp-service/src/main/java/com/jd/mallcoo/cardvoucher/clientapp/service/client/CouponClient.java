package com.jd.mallcoo.cardvoucher.clientapp.service.client;

//
//import com.github.lianjiatech.retrofit.spring.boot.core.RetrofitClient;
//import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
//import com.jd.mallcoo.cardvoucher.coupon.model.GetCVIDetailByIDAndUserModel;
//import com.jd.mallcoo.cardvoucher.coupon.model.GetMyCouponListModel;
//import com.jd.mallcoo.cardvoucher.coupon.model.GetRuleDetailByIDModel;
//import com.jd.mallcoo.cardvoucher.coupon.param.GetCVIDetailByIDAndUserParam;
//import com.jd.mallcoo.cardvoucher.coupon.param.GetMyCouponListParam;
//import com.jd.mallcoo.cardvoucher.coupon.param.GetRuleDetailByIDParam;
//import retrofit2.http.Body;
//import retrofit2.http.POST;
//
//import java.util.List;
//
//@RetrofitClient(baseUrl = "${coupon.service:http://localhost:9999/}")
//public interface CouponClient {
//
//    @POST("Coupon/Query/v1/GetRuleDetail/ByID")
//    CouponResult<GetRuleDetailByIDModel> getRuleDetailByID(@Body GetRuleDetailByIDParam request);
//
//    @POST("Coupon/Query/v1/CouponDetail/ByIDAndUser")
//    CouponResult<GetCVIDetailByIDAndUserModel> getCVIDetailByIDAndUser(GetCVIDetailByIDAndUserParam getCouponRequest);
//
//    @POST("Coupon/Query/v1/MyCouponList/BySearch")
//    CouponResult<List<GetMyCouponListModel>> getMyCouponList(GetMyCouponListParam request);
//}
