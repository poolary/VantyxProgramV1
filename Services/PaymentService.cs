using System;
using System.Collections.Generic;
using System.Text;
using MercadoPago.Config;
using System.Net;
using MercadoPago.Client.Preference;
using MercadoPago.Client.Common;
using System.Xml;
using ECommerce.Model.Identity;
using ECommerce.Model;
using ECommerce.Dto.Request;
using Microsoft.AspNetCore.Mvc;
using ECommerce.Enums;
using ECommerce.Model.Payment;
using ECommerce.Model.Developer;
using ECommerce.Model.Communication;
using StackExchange.Redis;

namespace ECommerce.Services;

public class PaymentService(ILogger<PaymentService> logger, IConfiguration configuration)
{
    private static readonly PaymentModel payment;
    public async Task<IActionResult> RealizePayment(PaymentRequestDto dto)
    {
        try
        {
            var ACCESS_TOKEN = Environment.GetEnvironmentVariable("ACCESS_TOKEN_MP");
            var PUBLIC_kEY = configuration.GetValue<string>("Mercadopago:PublicKey");
            //Usar cookies para guardar sessçai e fazer isso aqyu i
            MercadoPagoConfig.AccessToken = ACCESS_TOKEN;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            logger.LogInformation(ACCESS_TOKEN);

            var request = new PreferenceRequest
            {
                Items = new List<PreferenceItemRequest>
                {
                    new PreferenceItemRequest
                    {
                    Id = Guid.NewGuid().ToString(),
                    Title = "Teste",
                    Description = "Descrição de teste",
                    CategoryId = "Development_Store_Brazillian_made_by_Poolary",
                    Quantity = 1,
                    CurrencyId = "BRL",
                    UnitPrice = 500
                    }
                },
                MarketplaceFee = 0,
                Payer = new PreferencePayerRequest
                {
                    Name = "Eduardo",
                    Surname = "Ribeiro",
                    Email = "Testmail@gmail.com",
                    Identification = new IdentificationRequest
                    {
                        Number = "73991113989",
                        Type = null
                    },
                    Address = new AddressRequest
                    {
                        StreetName = null,
                        StreetNumber = 0000,
                        ZipCode = null
                    },
                    Phone = new PhoneRequest
                    {
                        AreaCode = null,
                        Number = null
                    }

                },
                BackUrls = new PreferenceBackUrlsRequest
                {
                    Success = "https://localhost:57897/Success",
                    Failure = "https://localhost:57897/Failure",
                    Pending = "https://localhost:57897/Pending"
                },
                AutoReturn = "approved",
                BinaryMode = true,
                PaymentMethods = new PreferencePaymentMethodsRequest
                {
                    ExcludedPaymentMethods = [],
                    ExcludedPaymentTypes = [],
                    Installments = 2
                },
                StatementDescriptor = "Sistema de vendas - Weave - Compre serviços, nuvem ou host!",
                ExternalReference = payment.ExternalReference = $"Reference: {Guid.NewGuid().ToString()}.",
                Expires = true,
                ExpirationDateFrom = DateTime.UtcNow.ToLocalTime(),
                ExpirationDateTo = DateTime.Now.AddMinutes(20)
            };

            var client = new PreferenceClient();
            var preference = await client.CreateAsync(request);
            logger.LogInformation(preference.AdditionalInfo);
            logger.LogInformation(preference.Purpose);
            logger.LogInformation($" INIT POINT => {preference.InitPoint}");
            return new RedirectResult(preference.InitPoint);
        } 
        catch (Exception ex)
        {
            logger.LogError($"{ex.Message}, ", ex);
            throw new Exception();
        }
    }
    public IActionResult Sucess([FromQuery] PaymentRequestDto paymentRequest) { return new OkObjectResult(paymentRequest); }
    public IActionResult Failure([FromQuery] PaymentRequestDto paymentRequest) { return new OkObjectResult(paymentRequest); }
    public IActionResult Pending([FromQuery] PaymentRequestDto paymentRequest) { return new OkObjectResult(paymentRequest); }

}

