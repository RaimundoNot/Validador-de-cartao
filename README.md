# Validador de Bandeiras de Cartão de Crédito

## Descrição

Aplicação console em C# que valida e identifica a bandeira de cartões de crédito, além de verificar a integridade do número usando o algoritmo de Luhn.

## Funcionalidades

- **Identificação de Bandeiras**: Reconhece Visa, American Express, Discover, Hipercard, MasterCard e Elo
- **Validação Luhn**: Verifica se o dígito verificador do cartão é válido
- **Interface Interativa**: Loop contínuo que permite múltiplas validações
- **Tratamento de Entrada**: Remove espaços e hífens, valida apenas dígitos

## Como Usar

1. Execute o programa
2. Digite o número do cartão (com ou sem espaços/hífens)
3. O programa exibirá a bandeira e a validade do dígito verificador
4. Digite `sair` para encerrar

## Exemplos de Entrada

```
4532 1234 5678 9010  (Visa)
5412 7512 3412 3456  (MasterCard)
3782 822463 10005    (American Express)
```
