routes.MapRoute(
    name: "Default",
    url: "{controller}/{action}/{id}",
    defaults: new { controller = "Notes", action = "Index", id = UrlParameter.Optional }
);
