package com.example.demo.mapstruct;

import com.example.demo.entity.Product;
import com.example.demo.vo.ProductVO;
import org.mapstruct.Mapper;

@Mapper(componentModel = "spring")
public interface ProductMapper {
    ProductVO toVO(Product product);
}
