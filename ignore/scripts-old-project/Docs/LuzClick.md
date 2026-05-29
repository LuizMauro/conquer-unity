# LuzClick.cs
Efeito visual de luz pontual que aparece onde o jogador clicou e desaparece gradualmente.

## Funcionalidades
- Luz começa com intensidade 2 e vai diminuindo até 0
- Destrói o GameObject automaticamente ao terminar

## Parâmetros (Inspector)
| Campo | Descrição | Padrão |
|-------|-----------|--------|
| duracao | Tempo em segundos até a luz sumir | 0.5 |

## Requisitos
- Componente Light no mesmo GameObject (criado automaticamente pelo Inicio.cs)

## Como funciona

### Start()
- Pega referência do componente Light no mesmo objeto
- Inicializa o `timer` com o valor de `duracao`

### Update()
- Decrementa o `timer` a cada frame
- Calcula a intensidade da luz proporcionalmente ao tempo restante: `Lerp(0, 2, timer/duracao)` — quando timer está cheio a luz é forte, quando chega a 0 a luz apaga
- Quando `timer <= 0`, destrói o GameObject inteiro (luz + objeto)
