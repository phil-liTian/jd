# Mysql
# Order
ShopID,OrderTradeID,OrderTradeNo,OrderNo, UID, MallID,  

#OrderDetail
OrderID, OrderTradeID, ShopID

#OrderTrade
MallID, UID,OrderTradeNo

#Product
MallID, ShopID, Name, ProductTypeID, BrandID,Code,Price


#ProductSpec
ProductID, PropertyValueIds, IsDefault

#ProductSpecExpenses
ProductID, ProductSpecID, 

#ProductPropertyValue
ProductID

#ProductDesc
ProductID

#ProductProperty
ProductID










#Mongodb

#Region
ParentID 

#Brand 
ProductTypeBasicID

#CustomerCategory
MallID

#ProductCategoryMap
CustomerCategoryIDList
ProductID

#ProductTypeBasic
ParentID

#ProductTypePropertyBasic 
£ûProductTypeBasicID,PropertyID £ý
ProductTypeBasicID

#ProductTypePropertyValueBasic
ProductTypeBasicID
£ûPropertyID, ProductTypeBasicID£ý

#ProductType
MallID
MallID£¬ParentPositionTypeBasicID

#CustomerCategoryChosen
MallID

#ProductChosenCategory
MallID

#ProductChosen
MallID
CategoryID

#FocusPhotos
MallID

#Comment
RefID

#CommentStatics
RefID

#DeliveryCoupon
OrderID, 
ShopID
SVCode

#Express
OrderID,

#ExpressFollow
ExpressID
{ExpressNumber,CompanyCode}
FollowTime

#Photo
{RID}  

#ShoppingCart
{UID}

#UserAddress
{UID}

#DeliverTemplate
ShopID

