package com.jd.mallcoo.tuan.common.config;

import java.util.Comparator;

/**
 * 主要用于文件名的比较。
 */
public class StringNumberComparer implements Comparator<String> {

    @Override
    public int compare(String x, String y) {
        if (x == null || y == null)
            throw new IllegalArgumentException("Parameters can't be null");
        char[] arr1 = x.toCharArray();
        char[] arr2 = y.toCharArray();
        int i = 0, j = 0;
        while (i < arr1.length && j < arr2.length) {
            int o = 0;
            if (Character.isDigit(arr1[i]) && Character.isDigit(arr2[j])) {
                String s1 = "", s2 = "";
                while (i < arr1.length && Character.isDigit(arr1[i])) {
                    if (o > 18)
                        break;
                    s1 += arr1[i];
                    i++;
                    o++;
                }
                o = 0;
                while (j < arr2.length && Character.isDigit(arr2[j])) {
                    if (o > 18)
                        break;
                    s2 += arr2[j];
                    o++;
                    j++;
                }
                if (Long.parseLong(s1) > Long.parseLong(s2)) {
                    return 1;
                }
                if (Long.parseLong(s1) < Long.parseLong(s2)) {
                    return -1;
                }
            } else {
                if (arr1[i] > arr2[j]) {
                    return 1;
                }
                if (arr1[i] < arr2[j]) {
                    return -1;
                }
                i++;
                j++;
            }
        }
        if (arr1.length == arr2.length) {
            return 0;
        } else {
            return arr1.length > arr2.length ? 1 : -1;
        }
    }
}