package com.jd.mallcoo.common.utils;

import java.time.Duration;
import java.time.LocalTime;
import java.time.format.DateTimeFormatter;
import java.time.format.DateTimeParseException;

public class DurationUtil {

    private static final DateTimeFormatter TIME_FORMATTER = DateTimeFormatter.ofPattern("HH:mm");

    public static Duration convert(String timeString) {
        try {
            LocalTime time = LocalTime.parse(timeString, TIME_FORMATTER);
            return Duration.ofHours(time.getHour()).plusMinutes(time.getMinute());
        } catch (DateTimeParseException e) {
            throw new IllegalArgumentException("Invalid time format. Expected format is HH:mm", e);
        }
    }
}
