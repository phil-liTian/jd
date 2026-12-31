package com.jd.mallcoo.track.rest.validators;

import org.apache.commons.lang3.StringUtils;
import org.springframework.stereotype.Component;

import javax.validation.ConstraintValidator;
import javax.validation.ConstraintValidatorContext;

/**
 * 校验埋点标识
 *
 * @author gonghaimin
 */
@Component
public class ValidMarkValidator implements ConstraintValidator<MarkValidation, String> {
    private static String pattern = "^\\{.*\\}$";
    //private static String[] invalidMarks = {"SplashActivity", "FristLoginActivity", "MainActivity"};

    @Override
    public void initialize(MarkValidation constraintAnnotation) {
        ConstraintValidator.super.initialize(constraintAnnotation);
    }

    @Override
    public boolean isValid(String s, ConstraintValidatorContext constraintValidatorContext) {
        if (StringUtils.isBlank(s)) {
            return false;
        }
        if (s.equals("undefined")) {
            return false;
        }
        if (s.matches(pattern)) {
            return false;
        }
      /*  if (Arrays.stream(invalidMarks).anyMatch(x -> s.contains(x))) {
            return false;
        }*/
        return true;
    }
}
