# Good Hamburger API

Sistema de pedidos para a lanchonete Good Hamburger, feito em C# com ASP.NET Core.

---

## Como rodar

1. Necessita de ter o [.NET 10] instalado
2. Clone o repositório e entre na pasta:
```bash
git clone https://github.com/SEU_USUARIO/SEU_REPOSITORIO.git
cd GoodHamburguer
```
3. Rode a API:
```bash
cd GoodHamburger.API
dotnet run
```
4. A API vai rodar em `http://localhost:5168`

---

## O que o sistema faz

- Mostra o cardápio da lanchonete
- Permite criar, ver, editar e remover pedidos
- Calcula automaticamente descontos conforme a combinação de itens

---

## Cardápio

| ID | Item | Preço |
|----|------|-------|
| 1 | X Burger | R$ 5,00 |
| 2 | X Egg | R$ 4,50 |
| 3 | X Bacon | R$ 7,00 |
| 4 | Batata frita | R$ 2,00 |
| 5 | Refrigerante | R$ 2,50 |

---

## Descontos

| Combinação | Desconto |
|------------|----------|
| Sanduíche + Batata + Refrigerante | 20% |
| Sanduíche + Refrigerante | 15% |
| Sanduíche + Batata | 10% |
| Só sanduíche | Sem desconto |

---

## Rotas disponíveis

| Método | Rota | O que faz |
|--------|------|-----------|
| GET | `/menu` | Mostra o cardápio |
| GET | `/orders` | Lista todos os pedidos |
| GET | `/orders/{id}` | Busca um pedido pelo número |
| POST | `/orders` | Cria um novo pedido |
| PUT | `/orders/{id}` | Edita um pedido |
| DELETE | `/orders/{id}` | Remove um pedido |

Para criar um pedido, envie os IDs dos itens desejados:
```json
{
  "menuItemIds": [1, 4, 5]
}
```

---

## Testes

Para rodar os testes automatizados:
```bash
dotnet test GoodHamburger.slnx
```

São 15 testes cobrindo todas as regras de desconto e validações dos pedidos.

---

## O que ficou de fora

- Frontend em Blazor não foi implementado por limitação de tempo
- Os pedidos são salvos em memória e se perdem ao reiniciar o servidor