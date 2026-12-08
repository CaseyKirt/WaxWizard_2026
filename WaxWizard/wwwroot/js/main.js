(function ($) {
  "use strict";

  document.addEventListener("DOMContentLoaded", function () {
    function tabContentFunction() {
      const tabs = document.querySelectorAll("[data-tab-target]");
      const tabContents = document.querySelectorAll(".tab-content-wrap");
      const waxWrap = document.querySelector(".wax-wrap");
      tabs.forEach((tab, index) => {
        tab.addEventListener("click", () => {
          let target = document.querySelector(tab.dataset.tabTarget);
          tabContents.forEach((tabContent) => {
            tabContent.classList.remove("active");
          });

          tabs.forEach((tab) => {
            tab.classList.remove("active");
          });
          tab.classList.add("active");
          target.classList.add("active");

          // Remove any existing color class from waxWrap
          waxWrap.classList.remove("recreation-bg", "professional-bg");
          if (index === 0) {
            waxWrap.classList.add("recreation-bg");
          } else if (index === 1) {
            waxWrap.classList.add("professional-bg");
          }
        });
      });
    }
    tabContentFunction();

    document.addEventListener("resize", function () { })
    window.addEventListener('scroll', function () { })
  })

  $(document).ready(function () {

    // ============== Calender ================= //
    function Calendar() {
      let currentDate = new Date();

      function updateCalendar() {
        let calendar = $("#calendar");
        calendar.empty();

        for (let i = -1; i <= 1; i++) {
          let monthDate = new Date(currentDate);
          monthDate.setMonth(currentDate.getMonth() + i);

          let monthContainer = $("<div>").addClass("month");

          let daysContainer = $("<div>").addClass("days");

          // Array of French day names
          let dayNames = ['S', 'M', 'T', 'W', 'T', 'F', 'S'];

          // Add day names to the container with a different class
          for (let dayName of dayNames) {
            daysContainer.append($("<div>").addClass("day-name").text(dayName));
          }

          let firstDay = new Date(monthDate.getFullYear(), monthDate.getMonth(), 1);
          let lastDay = new Date(monthDate.getFullYear(), monthDate.getMonth() + 1, 0);

          for (let j = 0; j < firstDay.getDay(); j++) {
            // Add empty cells for days before the first day of the month
            daysContainer.append($("<div>").addClass("day"));
          }

          for (let j = 1; j <= lastDay.getDate(); j++) {
            let day = $("<div>").addClass("day").text(j);


              // Add the gray_date class to specific date numbers
              // determine today and the next seven dates this month and next month
              let selectdatestart = new Date();
              selectdatestart = currentDate.getDate();

              let selectdate1 = new Date(currentDate);
              selectdate1.setDate(currentDate.getDate() + 1);
              selectdate1 = selectdate1.getDate();

              let selectdate2 = new Date(currentDate);
              selectdate2.setDate(currentDate.getDate() + 2);
              selectdate2 = selectdate2.getDate();

              let selectdate3 = new Date(currentDate);
              selectdate3.setDate(currentDate.getDate() + 3);
              selectdate3 = selectdate3.getDate();

              let selectdate4 = new Date(currentDate);
              selectdate4.setDate(currentDate.getDate() + 4);
              selectdate4 = selectdate4.getDate();

              let selectdate5 = new Date(currentDate);
              selectdate5.setDate(currentDate.getDate() + 5);
              selectdate5 = selectdate5.getDate();

              let selectdate6 = new Date(currentDate);
              selectdate6.setDate(currentDate.getDate() + 6);
              selectdate6 = selectdate6.getDate();

              let selectdate7 = new Date(currentDate);
              selectdate7.setDate(currentDate.getDate() + 7);
              selectdate7 = selectdate7.getDate();
                

              if (j === selectdatestart || j === selectdate1 || j === selectdate2 || j === selectdate3 || j === selectdate4 || j === selectdate5 || j === selectdate6 || j === selectdate7) {

                  day.addClass("gray_date");


            }

            // Add click event listener to each day
            day.on("click", function () {
              // Loading();
              $(".day.selected_date").removeClass("selected_date");
              $(this).addClass("selected_date");


              var date = $(this).html();
              var get_year = $(this).closest(".calender_wrapper").find(".current_year").html();
              var getmonth = $(this).closest(".calender_wrapper").find(".current_month").html();

                $(this).closest(".pick_date_wrap").find(".pick_date").val(getmonth + " / " + date  + " / " + get_year);

              $(".month_year").html();
              $(".date").html(date);
            });

            daysContainer.append(day);
          }

          monthContainer.append(daysContainer);
          calendar.append(monthContainer);
        }

        calendar.css("transform", "translateX(-100%)");

        // Update current month and year display
        $("#current-month-year").text(currentDate.toLocaleString('us-en', { month: 'long', year: 'numeric' }));
        $(".current_month").text(currentDate.toLocaleString('us-en', { month: '2-digit' }));
        $(".current_year").text(currentDate.toLocaleString('us-en', { year: 'numeric' }));



      }

      updateCalendar();

      $("#prev-btn").on("click", function () {
        currentDate.setMonth(currentDate.getMonth() - 1);
        updateCalendar();
      });

      $("#next-btn").on("click", function () {
        currentDate.setMonth(currentDate.getMonth() + 1);
        updateCalendar();
      });
    }
    Calendar();



    $('.pick_date').on("click", function () {
      $(this).closest('.pick_date_wrap').find(".calender_wrapper").toggle();
    });

    $(document).on('click', function (event) {
      if (!$(event.target).closest('.calender_wrapper, .pick_date_wrap').length) {
        $('.calender_wrapper').hide(); // Hide all calendar wrappers
      }
    });

  })

})(jQuery);

