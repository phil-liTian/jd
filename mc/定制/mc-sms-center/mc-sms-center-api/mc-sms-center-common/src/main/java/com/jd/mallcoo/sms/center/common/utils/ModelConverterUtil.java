package com.jd.mallcoo.sms.center.common.utils;


import org.modelmapper.ModelMapper;
import org.modelmapper.convention.MatchingStrategies;

import java.util.ArrayList;
import java.util.List;
import java.util.Objects;
import java.util.stream.Collectors;

/**
 * @author lxq
 * @date 2023-04-25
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
    public static <R> List<R> toVos(List<?> dos, Class<R> clazz,AdviceConvert fun) {
        if (dos==null || dos.isEmpty()) {
            return new ArrayList<>();
        }
        return dos.stream()
                .map(obj -> toVo(obj, clazz,fun))
                .filter(Objects::nonNull)
                .collect(Collectors.toList());
    }
}
