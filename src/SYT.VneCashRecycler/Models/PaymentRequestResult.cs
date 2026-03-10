using SYT.VneCashRecycler.ValueObjects;

namespace SYT.VneCashRecycler.Models;

public sealed record PaymentRequestResult(PaymentId PaymentId, MoneyCents Amount);
