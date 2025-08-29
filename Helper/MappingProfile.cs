using AutoMapper;
using OishiBite.Models;
using OishiBite.Models.AdminModels;
using OishiBite.Models.Cart;
using OishiBite.Models.Menu;
using OishiBite.Models.OrdersModels;
using System.Globalization;
namespace OishiBite.Helper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Order to OrderListItemViewModel mapping
            CreateMap<Order, OrderListItemViewModel>()
                .ForMember(dest => dest.OrderDateFormatted,
                    opt => opt.MapFrom(src => src.OrderDate.ToString("MMMM dd, yyyy")))
                .ForMember(dest => dest.DeliveredDateFormatted,
                    opt => opt.MapFrom(src => src.DeliveredDate.HasValue
                        ? src.DeliveredDate.Value.ToString("MMMM dd, yyyy")
                        : "Not Delivered"))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.TotalItems,
                    opt => opt.MapFrom(src => src.OrderItems != null ? src.OrderItems.Sum(oi => oi.Quantity) : 0))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount));

            // Order to OrderDetailViewModel mapping
            CreateMap<Order, OrderDetailViewModel>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod))
                .ForMember(dest => dest.DeliveryAddress, opt => opt.MapFrom(src => src.ShippingAddress))
                .ForMember(dest => dest.ContactNumber, opt => opt.MapFrom(src => src.User != null ? src.User.Phone : ""))
                .ForMember(dest => dest.MenuItems, opt => opt.MapFrom(src => src.OrderItems));

            // Order to OrderConfirmationViewModel mapping
            CreateMap<Order, OrderConfirmationViewModel>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))
                .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(src => src.ShippingAddress))
                .ForMember(dest => dest.PaymentMethod, opt => opt.MapFrom(src => src.PaymentMethod))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems));

            // OrderItem to OrderItemDetailViewModel mapping
            CreateMap<OrderItem, OrderItemDetailViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name)) // Use snapshot name from OrderItem
                .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.ImagePath) ? "/images/menu/placeholder.png" : src.ImagePath))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price));

            // OrderItem to OrderItemViewModel mapping
            CreateMap<OrderItem, OrderItemViewModel>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src =>
                    string.IsNullOrEmpty(src.ImagePath) ? "/images/menu/placeholder.png" : src.ImagePath))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.Price * src.Quantity));

            // Order to AdminOrderListItemViewModel mapping
            CreateMap<Order, AdminOrderListItemViewModel>()
                .ForMember(dest => dest.OrderId, opt => opt.MapFrom(src => src.OrderId))
                .ForMember(dest => dest.OrderDate, opt => opt.MapFrom(src => src.OrderDate))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
                .ForMember(dest => dest.TotalAmount, opt => opt.MapFrom(src => src.TotalAmount))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.User != null ? src.User.FullName : "Unknown"))
                .ForMember(dest => dest.TotalItems,
                    opt => opt.MapFrom(src => src.OrderItems != null ? src.OrderItems.Sum(oi => oi.Quantity) : 0));

            // Order to AdminOrderDetailViewModel mapping
            CreateMap<Order, AdminOrderDetailViewModel>()
                .ForMember(dest => dest.Order, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.User, opt => opt.MapFrom(src => src.User))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.OrderItems.ToList()));

            // Alternative mappings for different scenarios

            // MenuItem to OrderItem mapping (for when creating orders from cart)
            CreateMap<CartItem, OrderItem>()
                .ForMember(dest => dest.OrderItemId, opt => opt.Ignore())
                .ForMember(dest => dest.OrderId, opt => opt.Ignore())
                .ForMember(dest => dest.Order, opt => opt.Ignore())
                .ForMember(dest => dest.M_Id, opt => opt.MapFrom(src => src.M_Id))
                .ForMember(dest => dest.MenuItem, opt => opt.Ignore())
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name))
                .ForMember(dest => dest.ImagePath, opt => opt.MapFrom(src => src.ImagePath))
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Quantity))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Price))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            // Users to basic info mapping (if needed)
            CreateMap<Users, CustomerInfoViewModel>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.FullName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.ShippingAddress, opt => opt.MapFrom(src => src.ShippingAddress));

            CreateMap<MenuItem, MenuItemViewModel>()
            .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.ReviewCount))
            .ForMember(dest => dest.Rating, opt => opt.MapFrom(src => src.Rating));


        }

        public static string GetStatusBadgeClass(string status)
        {
            return status switch
            {
                OrderStatus.Completed => "bg-success",
                OrderStatus.Cancelled => "bg-danger",
                OrderStatus.InProgress => "bg-primary",
                OrderStatus.Delivered => "bg-info",
                OrderStatus.Pending => "bg-warning",
                _ => "bg-secondary"
            };
        }
        public static string FormatNpr(decimal amount)
        {
            return amount.ToString("C", CultureInfo.GetCultureInfo("en-NP"));
        }
    }
}