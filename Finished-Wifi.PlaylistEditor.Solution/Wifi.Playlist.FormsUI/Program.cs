using Autofac;
using Autofac.Extensions.DependencyInjection;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows.Forms;
using Wifi.Playlist.Application.Behaviors;
using Wifi.Playlist.Application.Commands;
using Wifi.Playlist.Application.Notifications;
using Wifi.Playlist.CoreTypes;
using Wifi.Playlist.Factories;
using Wifi.Playlist.WeatherExtension;

namespace Wifi.Playlist.FormsUI
{
    //Alias muss innerhalb des Namespace stehen: sonst würde der Namespace
    //Wifi.Playlist.Application die Klasse System.Windows.Forms.Application verdecken
    using Application = System.Windows.Forms.Application;

    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            //builder erzeugen
            var builder = new ContainerBuilder();

            //typen registrieren
            //builder.RegisterType<DummyEditor>().As<INewPlaylistDataProvider>();
            builder.RegisterType<NewPlaylistForm>().As<INewPlaylistDataProvider>();
            
            builder.RegisterType<PlaylistItemFactory>().As<IPlaylistItemFactory>();
            builder.RegisterType<RepositoryFactory>().As<IRepositoryFactory>();
            builder.RegisterType<PlaylistFactory>().As<IPlaylistFactory>();

            //builder.RegisterType<CurrentWeatherService>().As<ICurrentWeatherService>();
            builder.RegisterType<CurrentWeatherProxy>().As<ICurrentWeatherService>();

            //MainForm ist zugleich Handler der PlaylistChangedNotification und der LogNotification (Ausgabe in txt_logOutput).
            //SingleInstance: MediatR muss genau die angezeigte Form benachrichtigen, keine neue Instanz.
            builder.RegisterType<MainForm>()
                   .AsSelf()
                   .As<INotificationHandler<PlaylistChangedNotification>>()
                   .As<INotificationHandler<LogNotification>>()
                   .SingleInstance();

            //MediatR: IMediator + alle Handler aus Wifi.Playlist.Application registrieren,
            //LoggingBehavior umschliesst jeden Request (Commands und Queries)
            var services = new ServiceCollection();
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(CreatePlaylistCommand).Assembly);
                cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            });
            builder.Populate(services);

            //container erzeugen
            var container = builder.Build();

            //Typen erzeugen lassen
            var mainForm = container.Resolve<MainForm>();
                        
            if(args.Length == 1)
            {
                mainForm.LoadPlaylist(args[0]);
            }            

            Application.Run(mainForm);
        }
    }
}
