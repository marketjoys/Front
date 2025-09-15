/*$(document).ready(function () {
    $('#uplodfile').DataTable();
    GetCompanyProfile();
});*/

/*file upload here*/
/*$(function () {
    $('#profile_image').change(function (e) {
        var img = URL.createObjectURL(e.target.files[0]);
        $('.user-img').attr('src', img);
    });
});*/


/*editable textbox*/
$(document).ready(function () {

    $('.edit').click(function () {
        $(this).hide();
        $(this).prev().hide();
        $(this).next().show();
        $(this).next().select();
    });


    $('input[type="text"].infojoy').blur(function () {
        if ($.trim(this.value) == '') {
            this.value = (this.defaultValue ? this.defaultValue : '');
        }
        else {
            $(this).prev().prev().html(this.value);
        }

        $(this).hide();
        $(this).prev().show();
        $(this).prev().prev().show();
    });

    $('input[type="text"].infojoy').keypress(function (event) {
        if (event.keyCode == '13') {
            if ($.trim(this.value) == '') {
                this.value = (this.defaultValue ? this.defaultValue : '');
            }
            else {
                $(this).prev().prev().html(this.value);
            }

            $(this).hide();
            $(this).prev().show();
            $(this).prev().prev().show();
        }
    });

});

$(function () {
    $('[data-toggle="tooltip"]').tooltip();
});

$(document).ready(function () {
    //*table hide and show click on checkbox*/
    $(".tbl-fname").show();
    $(".tbl-lname").show();
    $(".tbl-title").show();
    $(".tbl-email").show();

    $(".tbl-dphone").hide();
    $(".tbl-elinkedin").hide();
    $(".tbl-dept").hide();
    $(".tbl-efacebook").hide();
    $(".tbl-etwitter").hide();
    $(".tbl-cname").show();
    $(".tbl-country").show();
    $(".tbl-curl").show();
    $(".tbl-address").hide();
    $(".tbl-city").hide();
    $(".tbl-phone").show();
    $(".tbl-fax").hide();
    $(".tbl-zcode").hide();
    $(".tbl-state").show();
    $(".tbl-esize").show();
    $(".tbl-tzone").hide();
    $(".tbl-sindustype").hide();
    $(".tbl-industype").show();
    $(".tbl-clinkedin").hide();
    $(".tbl-cfacebook").hide();
    $(".tbl-ctwitter").hide();
    $(".tbl-scode").hide();
    $(".tbl-revenue").hide();
    $(".tbl-about").hide();
    $(".tbl-extension").hide();
    $(".tbl-rcode").hide();
    $(".tbl-tech").hide();
    $(".tbl-keyword").hide();

    //*default open diasabled*/
    $(".m-fname").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-fname").show();
        } else {
            $(".tbl-fname").hide();
        }
    });
    $(".m-lname").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-lname").show();
        } else {
            $(".tbl-lname").hide();
        }
    });
    $(".m-title").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-title").show();
        } else {
            $(".tbl-title").hide();
        }
    });
    $(".m-email").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-email").show();
        } else {
            $(".tbl-email").hide();
        }
    });
    //*default open diasabled*/

    $(".m-dphone").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-dphone").show();
        } else {
            $(".tbl-dphone").hide();
        }
    });
    $(".m-elinkedin").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-elinkedin").show();
        } else {
            $(".tbl-elinkedin").hide();
        }
    });
    $(".m-dept").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-dept").show();
        } else {
            $(".tbl-dept").hide();
        }
    });
    $(".m-efacebook").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-efacebook").show();
        } else {
            $(".tbl-efacebook").hide();
        }
    });
    $(".m-etwitter").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-etwitter").show();
        } else {
            $(".tbl-etwitter").hide();
        }
    });
    $(".m-cname").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-cname").show();
        } else {
            $(".tbl-cname").hide();
        }
    });
    $(".m-country").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-country").show();
        } else {
            $(".tbl-country").hide();
        }
    });
    $(".m-curl").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-curl").show();
        } else {
            $(".tbl-curl").hide();
        }
    });
    $(".m-address").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-address").show();
        } else {
            $(".tbl-address").hide();
        }
    });
    $(".m-city").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-city").show();
        } else {
            $(".tbl-city").hide();
        }
    });
    $(".m-phone").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-phone").show();
        } else {
            $(".tbl-phone").hide();
        }
    });
    $(".m-fax").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-fax").show();
        } else {
            $(".tbl-fax").hide();
        }
    });
    $(".m-zcode").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-zcode").show();
        } else {
            $(".tbl-zcode").hide();
        }
    });
    $(".m-state").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-state").show();
        } else {
            $(".tbl-state").hide();
        }
    });
    $(".m-esize").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-esize").show();
        } else {
            $(".tbl-esize").hide();
        }
    });
    $(".m-tzone").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-tzone").show();
        } else {
            $(".tbl-tzone").hide();
        }
    });
    $(".m-sindustype").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-sindustype").show();
        } else {
            $(".tbl-sindustype").hide();
        }
    });
    $(".m-industype").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-industype").show();
        } else {
            $(".tbl-industype").hide();
        }
    });
    $(".m-clinkedin").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-clinkedin").show();
        } else {
            $(".tbl-clinkedin").hide();
        }
    });
    $(".m-cfacebook").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-cfacebook").show();
        } else {
            $(".tbl-cfacebook").hide();
        }
    });
    $(".m-ctwitter").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-ctwitter").show();
        } else {
            $(".tbl-ctwitter").hide();
        }
    });
    $(".m-scode").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-scode").show();
        } else {
            $(".tbl-scode").hide();
        }
    });
    $(".m-revenue").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-revenue").show();
        } else {
            $(".tbl-revenue").hide();
        }
    });
    $(".m-about").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-about").show();
        } else {
            $(".tbl-about").hide();
        }
    });
    $(".m-extension").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-extension").show();
        } else {
            $(".tbl-extension").hide();
        }
    });
    $(".m-rcode").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-rcode").show();
        } else {
            $(".tbl-rcode").hide();
        }
    });
    $(".m-tech").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-tech").show();
        } else {
            $(".tbl-tech").hide();
        }
    });
    $(".m-keywords").click(function () {
        if ($(this).is(":checked")) {
            $(".tbl-keyword").show();
        } else {
            $(".tbl-keyword").hide();
        }
    });
}); 
