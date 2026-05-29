# Inicio.cs
Controlador principal do personagem. Inspirado na movimentação do Conquer Online.

## Funcionalidades
- **Click no chão** → personagem anda até o ponto (NavMeshAgent)
- **Ctrl + Click** → personagem pula em parábola até o ponto
- **Ctrl + Click durante pulo** → agenda o próximo pulo (encadeia pulos)
- **Luz no click** → cria uma luz pontual no local clicado

## Parâmetros (Inspector)
| Campo | Descrição | Padrão |
|-------|-----------|--------|
| corLuz | Cor da luz criada ao clicar | Amarelo |
| alturaMaxSalto | Altura máxima do arco do pulo | 3 |
| distanciaMaxSalto | Distância máxima que o personagem consegue pular | 15 |
| velocidadeSalto | Velocidade do pulo (maior = mais rápido) | 8 |

## Requisitos
- NavMeshAgent no GameObject
- NavMeshSurface baked no chão
- Personagem em um Layer separado (ex: "Player") para o Raycast não colidir consigo mesmo
- Câmera com tag "MainCamera"

## Como funciona

### Update()
O método Update é dividido em 3 blocos executados por frame:

1. **Input de pulo (Ctrl + Click)** — Lido antes de tudo para funcionar mesmo durante um pulo em andamento. Faz um Raycast do mouse até o chão. Se já está pulando, guarda o destino como próximo pulo. Se está no chão, inicia o pulo imediatamente.

2. **Processamento do pulo** — Se `pulando == true`, incrementa o `progressoPulo` (0 a 1) baseado no tempo. A posição horizontal é interpolada linearmente (Lerp) entre início e fim. A altura segue a fórmula `4 * altura * t * (1 - t)`, que gera uma parábola perfeita com pico no meio do trajeto. A altura é proporcional à distância (pulos curtos = arco baixo). Quando `progressoPulo >= 1`, aterrissa e verifica se tem próximo pulo enfileirado.

3. **Input de movimento (Click simples)** — Só executa se não está pulando. Faz Raycast e manda o NavMeshAgent andar até o ponto.

### Pular(destino)
- Calcula o destino no mesmo Y do personagem (ignora altura do terreno)
- Limita a distância ao `distanciaMaxSalto`
- Desativa o NavMeshAgent (para não conflitar com o controle manual da posição)
- Calcula a duração do pulo: `distância / velocidadeSalto`
- Rotaciona o personagem na direção do destino

### CriarLuz(posicao)
- Instancia um GameObject vazio com um componente Light (Point Light)
- Adiciona o script LuzClick que faz o fade out e destrói o objeto
