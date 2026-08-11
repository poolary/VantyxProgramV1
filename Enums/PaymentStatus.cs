namespace ECommerce.Enums
{
    public enum PaymentStatus
    {
        None,
        Pending,    //em aguardo
        Received,   //recebido
        Authorized, //banco autorizo
        Paid,       //tá pago
        Failed,     //falhou
        Chargeback, //contestado pelo proprio cliente no banco
        Refunded    //reembolso caso serviço seja porco
    }
}
