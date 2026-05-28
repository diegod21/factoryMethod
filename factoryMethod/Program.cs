using factoryMethod.Constructor;
using factoryMethod.Product;

double pagamento = 150;

MethodPayment PixPayment = new PixConstructor().CriarPagamento();
MethodPayment CreditCardPayment = new CreditCardConstructor().CriarPagamento();

PixPayment.Process(pagamento);
CreditCardPayment.Process(pagamento);

int compraId = 1;

