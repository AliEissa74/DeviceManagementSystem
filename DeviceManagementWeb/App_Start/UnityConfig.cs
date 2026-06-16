using System;
using DeviceManagement.DataAccess.Contracts;
using DeviceManagement.DataAccess.Repositories;
using DeviceManagement.Services.Contracts;
using DeviceManagement.Services.Services;
using Unity;

namespace DeviceManagementWeb
{
    /// <summary>
    /// Specifies the Unity configuration for the main container.
    /// </summary>
    public static class UnityConfig
    {
        #region Unity Container
        private static Lazy<IUnityContainer> container =
          new Lazy<IUnityContainer>(() =>
          {
              var container = new UnityContainer();
              RegisterTypes(container);
              return container;
          });

        /// <summary>
        /// Configured Unity Container.
        /// </summary>
        public static IUnityContainer Container => container.Value;
        #endregion

        // apply dependency injection for services and repositories
        public static void RegisterTypes(IUnityContainer container)
        {
            container.RegisterType<IDeviceService, DeviceService>();

            container.RegisterType<ICategoryService, CategoryService>();

            container.RegisterType<IPropertyService, PropertyService>();


            container.RegisterType<IDeviceRepository, DeviceRepository>();

            container.RegisterType<ICategoryRepository, CategoryRepository>();

            container.RegisterType<IPropertyRepository, PropertyRepository>();
            container.RegisterType<IDevicePropertyValueRepository, DevicePropertyValueRepository>();
        }
    }
}