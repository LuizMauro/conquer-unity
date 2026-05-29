# CameraConquer.cs
Câmera estilo Conquer Online — top-down com ângulo fixo, zoom com scroll e limites baseados no mapa.

## Funcionalidades
- **Segue o personagem** suavemente (ignora altura do pulo)
- **Scroll do mouse** → zoom in/out
- **Limites automáticos** → calcula bordas com base no Renderer do mapa
- **Margem configurável** → câmera para antes da borda do mapa

## Parâmetros (Inspector)
| Campo | Descrição | Padrão |
|-------|-----------|--------|
| alvo | Transform do personagem a seguir | — |
| distancia | Distância inicial da câmera | 15 |
| distanciaMin | Zoom máximo (mais perto) | 5 |
| distanciaMax | Zoom mínimo (mais longe) | 25 |
| anguloX | Ângulo de inclinação da câmera | 45 |
| suavidade | Suavidade do movimento da câmera | 5 |
| velocidadeZoom | Velocidade do zoom com scroll | 3 |
| mapa | GameObject do chão (Plane) | — |
| margem | Unidades antes da borda onde a câmera para | 3 |

## Requisitos
- Arrastar o personagem no campo "alvo"
- Arrastar o Plane no campo "mapa"

## Como funciona

### Start()
- Salva a posição Y inicial do personagem como `alturaBase` — a câmera nunca muda de referência vertical, evitando que suba/desça durante pulos.
- Pega o Renderer do mapa e calcula os limites XZ usando `bounds.center` e `bounds.extents`, subtraindo a margem configurada.

### LateUpdate()
Executa após o Update de todos os scripts (garante que o personagem já se moveu):

1. **Zoom** — Lê o scroll do mouse e ajusta `distancia`, limitando entre `distanciaMin` e `distanciaMax`.

2. **Offset** — Cria uma rotação fixa (`anguloX` graus no eixo X) e calcula o vetor de deslocamento da câmera em relação ao alvo. Isso posiciona a câmera "atrás e acima" do personagem.

3. **Clamp** — Pega a posição do alvo no plano XZ (usando `alturaBase` como Y fixo) e limita dentro dos bounds do mapa. Isso faz a câmera parar de seguir quando o personagem chega na borda.

4. **Suavização** — Usa `Vector3.Lerp` para mover a câmera suavemente até a posição desejada, evitando movimentos bruscos.
