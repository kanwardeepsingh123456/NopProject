/* Initializes the carousel using the theme's existing Owl Carousel instance -
   the same library/pattern nopCommerce's default theme already uses for the
   homepage "Featured products" and "Recently viewed products" carousels
   (see themes/DefaultClean/Content/js/public.script.js -> `$(".owl-carousel")`
   init calls). No new JS library is introduced. */
// (function ($) {
//     "use strict";

//     function initLimitedEditionOfferCarousel() {
//         var $root = $(".limited-edition-offer-carousel");
//         if (!$root.length || typeof $.fn.owlCarousel !== "function") {
//             return;
//         }

//         $root.each(function () {
//             var $el = $(this);
//             var $items = $el.find(".limited-edition-offer-items");
//             var itemsDesktop = parseInt($el.data("items-desktop"), 10) || 4;
//             var autoplay = $el.data("autoplay") === true || $el.data("autoplay") === "true";
//             var autoplayTimeout = parseInt($el.data("autoplay-timeout"), 10) || 5000;

//             $items.owlCarousel({
//                 loop: false,
//                 margin: 20,
//                 nav: true,
//                 navText: ["", ""],
//                 dots: true,
//                 autoplay: autoplay,
//                 autoplayTimeout: autoplayTimeout,
//                 autoplayHoverPause: true,
//                 responsive: {
//                     0: { items: 1 },
//                     480: { items: 2 },
//                     768: { items: 3 },
//                     992: { items: itemsDesktop }
//                 }
//             });
//         });
//     }

//     $(document).ready(initLimitedEditionOfferCarousel);
// })(jQuery);




(function ($) {

  "use strict";


  function initLimitedEditionOfferCarousel() {


    $(".limited-edition-offer-carousel").each(function () {


      var carouselContainer = $(this);

      var carousel = carouselContainer.find(
        ".limited-edition-offer-items"
      );


      if (!carousel.length) {
        return;
      }



      var autoplay =
        carouselContainer.data("autoplay") === true ||
        carouselContainer.data("autoplay") === "true";



      var autoplayTimeout =
        parseInt(
          carouselContainer.data("autoplay-timeout")
        ) || 5000;



      var desktopItems =
        parseInt(
          carouselContainer.data("items-desktop")
        ) || 4;



      if (carousel.hasClass("owl-loaded")) {
        return;
      }




      carousel.owlCarousel({

        loop: true,

        margin: 20,

        nav: true,

        dots: true,


        autoplay: autoplay,

        autoplayTimeout: autoplayTimeout,

        autoplayHoverPause: true,


        smartSpeed: 600,


        navText: [

          "<span>&lsaquo;</span>",

          "<span>&rsaquo;</span>"

        ],



        responsive: {


          0: {

            items: 1

          },


          480: {

            items: 2

          },


          768: {

            items: 3

          },


          1024: {

            items: desktopItems

          }


        }

      });


    });


  }




  $(document).ready(function () {

    initLimitedEditionOfferCarousel();

  });



  // nopCommerce ajax page refresh support
  $(document).ajaxComplete(function () {

    initLimitedEditionOfferCarousel();

  });



})(jQuery);