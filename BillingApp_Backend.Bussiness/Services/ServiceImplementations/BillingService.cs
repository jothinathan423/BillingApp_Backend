using AutoMapper;
using BillingApp_Backend.Data.Models;
using BillingApp_Backend.Bussiness.Infrastructure.CurrentUser;
using BillingApp_Backend.Bussiness.Services.ServiceInterfaces;
using BillingApp_Backend.Data.Repositories.IRepositories;
using BillingApp_Backend.Entity.Constants.ErrorMessages;
using BillingApp_Backend.Entity.Exceptions;
using BillingApp_Backend.Entity.Models.RequestDTO;
using BillingApp_Backend.Entity.Models.ResponseDTO;
using BillingApp_Backend.Entity.ResponseModels;
using Microsoft.AspNetCore.Http;
using Serilog;
using Microsoft.EntityFrameworkCore.Storage;

namespace BillingApp_Backend.Bussiness.Services.ServiceImplementations
{
    public class BillingService : IBillingService
    {
        private readonly IBillingRepo _billingRepo;
        private readonly IMapper _mapper;
        private readonly HttpContext? _context;
        private readonly IOrderRepo _orderRepo;
        private readonly IMenuItemRepo _menuItemRepo;

        public BillingService(IBillingRepo billingRepo, IMapper mapper, IHttpContextAccessor context, IOrderRepo orderRepo,
            IMenuItemRepo menuItemRepo)
        {
            _billingRepo = billingRepo;
            _mapper = mapper;
            _context = context.HttpContext;
            _orderRepo = orderRepo;
            _menuItemRepo = menuItemRepo;
        }
        public async Task<GenericAPIResponse<string>> SaveBillingOrders(SaveBillingOrderReqDto req)
        {
            var response = new GenericAPIResponse<string>();
            IDbContextTransaction transaction = null;
            try
            {
                if (req.Orders.Count == 0)
                    throw new UserFriendlyException(ApiErrorCodeMessages.OrdersEmpty);

                var orgId = UserClaims.GetCurrentOrgId(_context);
                var currentUserId = UserClaims.GetCurrentUserId(_context);

                var amount = req.Orders.Sum(x => x.Price * x.Quantity);

                if (amount != req.Amount)
                    throw new UserFriendlyException(ApiErrorCodeMessages.BillingAmountMismatch);
                using (transaction = await _menuItemRepo.GetContext().Database.BeginTransactionAsync())
                {
                    var billing = new Billing
                    {
                        OrganizationId = orgId,
                        OrdersCount = req.Orders.Count,
                        CustomerName = req.CustomerName,
                        ContactNumber = req.ContactNumber,
                        Amount = req.Amount,
                        CreatedBy = currentUserId.ToString(),
                    };

                    var billingResp = await _billingRepo.AddAsync(billing);

                    var ordersList = req.Orders.Select(x => new Order
                    {
                        BillingId = billing.BillingId,
                        MenuItemId = x.MenuItemId,
                        Price = x.Price,
                        Amount = x.Price * x.Quantity,
                        Quantity = x.Quantity,
                        CreatedBy = currentUserId.ToString(),
                    }).ToList();
                    var ordersListResp = await _orderRepo.AddRangeAsyc(ordersList);

                    //commit transaction
                    await transaction.CommitAsync();
                }
                return response.SucceesResponse(ApiErrorCodeMessages.BillingOrderSuccess);

            }
            catch (UserFriendlyException ex)
            {
                transaction?.Rollback();
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                transaction?.Rollback();
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<BillingsRespDto>> GetBillings(GetBillingsReqDto req)
        {
            var response = new GenericAPIResponse<BillingsRespDto>();
            try
            {
                var orgId = UserClaims.GetCurrentOrgId(_context);
                var result = await _billingRepo.GetBillingsByDateOrgAsync(req, orgId);
                var BillingResp = _mapper.Map<List<BillingRespDto>>(result);

                var BillingsList = new BillingsRespDto
                {
                    Billings = BillingResp,
                    FromDate = req.FromDate,
                    ToDate = req.ToDate
                };
                return response.SucceesResponse(BillingsList);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }

        public async Task<GenericAPIResponse<BillOrdersRespDto>> GetOrdersByBillingId(int billingId)
        {
            var response = new GenericAPIResponse<BillOrdersRespDto>();
            try
            {
                var orgId = UserClaims.GetCurrentOrgId(_context);
                var billing = await _billingRepo.GetBillingOrg(billingId, orgId);
                if (billing==null)
                    throw new UserFriendlyException(ApiErrorCodeMessages.InvalidBillingId);

                var billingOrders = await _orderRepo.GetOrdersByBillingIdAsync(billingId);
                var BillingsList = new BillOrdersRespDto
                {
                    BillingId = billingId,
                    BillingOrders = _mapper.Map<List<OrderRespDto>>(billingOrders),
                    ContactNumber = billing.ContactNumber,
                    CustomerName = billing.CustomerName,
                    CreatedAt = billing.CreatedAt
                };
                return response.SucceesResponse(BillingsList);
            }
            catch (UserFriendlyException ex)
            {
                return response.ErrorResponse(ex.Message);
            }
            catch (Exception ex)
            {
                Log.Error(ex, ex.Message);
                return response.InternalErrorResponse(ex);
            }
        }
    }
}
