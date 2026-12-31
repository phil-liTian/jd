package com.jd.mallcoo.invoicecenter.common.utils;

import org.modelmapper.ModelMapper;
import org.modelmapper.convention.MatchingStrategies;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * @author : penghaiqing3
 * @date : 2023/7/27 17:06
 * @desc : 文件描述
 */
public class ModelConverterUtil {
    private static final ModelMapper modelMapper = new ModelMapper();

    static {
        modelMapper.getConfiguration().setMatchingStrategy(MatchingStrategies.STRICT);
    }

    public static <R> R toVo(Object dto, Class<R> clazz) {
        if (dto == null) {
            return null;
        }
        return modelMapper.map(dto, clazz);
    }

    public static <R> R toVo(Object dto, Class<R> clazz,AdviceConvert fun){
        if (dto == null) {
            return null;
        }
        var data=modelMapper.map(dto, clazz);
        fun.adviceConvert(dto,data);
        return data;
    }

    public static <R> List<R> toVos(List<?> dos, Class<R> clazz) {
        if (dos==null || dos.isEmpty()) {
            return new ArrayList<>();
        }
        return dos.stream()
                .map(obj -> toVo(obj, clazz))
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
    }
}
