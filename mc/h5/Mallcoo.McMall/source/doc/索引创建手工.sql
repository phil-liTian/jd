-- 1 Order
ALTER TABLE `order` ADD INDEX ShopID (ShopID);  
ALTER TABLE `order` ADD INDEX OrderTradeID (OrderTradeID);  
ALTER TABLE `order` ADD INDEX OrderTradeNo (OrderTradeNo);  
ALTER TABLE `order` ADD INDEX OrderNo (OrderNo);  
ALTER TABLE `order` ADD INDEX UID (UID);  
ALTER TABLE `order` ADD INDEX MallID (MallID);  
ALTER TABLE `order` ADD INDEX CreateTime (CreateTime);  

-- 2 OrderDetail
ALTER TABLE `order_detail`  ADD INDEX OrderID (OrderID);  
ALTER TABLE `order_detail`  ADD INDEX OrderTradeID (OrderTradeID);  
ALTER TABLE `order_detail`  ADD INDEX ShopID (ShopID);  


-- 3 OrderTrade
ALTER TABLE `order_trade`  ADD INDEX MallID (MallID);  
ALTER TABLE `order_trade`  ADD INDEX UID (UID); 
ALTER TABLE `order_trade`  ADD INDEX OrderTradeNo (OrderTradeNo);

-- 4 Product

ALTER TABLE `product`  ADD INDEX MallID (MallID);  
ALTER TABLE `product`  ADD INDEX ShopID (ShopID);  
ALTER TABLE `product`  ADD INDEX `Name` (`Name`);  
ALTER TABLE `product`  ADD INDEX MallID (MallID);  
ALTER TABLE `product`  ADD INDEX ProductTypeID (ProductTypeID);  
ALTER TABLE `product`  ADD INDEX BrandID (BrandID);  
ALTER TABLE `product`  ADD INDEX `Code` (`Code`);  
ALTER TABLE `product`  ADD INDEX Price (Price);  

-- 5 ProductSpec

ALTER TABLE `product_desc`  ADD INDEX ProductID (ProductID);  


-- 6 ProductProperty

ALTER TABLE `product_property`  ADD INDEX ProductID (ProductID);  

-- 7 ProductPropertyValue

ALTER TABLE `product_property_value`  ADD INDEX ProductID (ProductID);  

-- 8 ProductSpec

ALTER TABLE `product_spec`  ADD INDEX ProductID (ProductID);  
ALTER TABLE `product_spec`  ADD FULLTEXT INDEX PropertyValueIds (PropertyValueIds); 
ALTER TABLE `product_spec`  ADD INDEX IsDefault (IsDefault);  


-- 9 ProductSpecExpenses

ALTER TABLE `product_spec_expenses`  ADD INDEX ProductID (ProductID);  
ALTER TABLE `product_spec_expenses`  ADD INDEX ProductSpecID (ProductSpecID);  




















