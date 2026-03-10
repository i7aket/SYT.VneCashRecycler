using SYT.VneCashRecycler.ValueObjects;

namespace SYT.VneCashRecycler.Models;

public sealed record PendingPaymentList(IReadOnlyList<PaymentId> PaymentIds);
