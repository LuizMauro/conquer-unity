# Conquer Online 2.0 - MVP Unity Setup Guide

## Configuração Rápida (3 passos)

### 1. Criar as Cenas

No Unity Editor:
1. **File > New Scene** → Salve como `Assets/Scenes/BootScene.unity`
2. **File > New Scene** → Salve como `Assets/Scenes/MenuScene.unity`
3. **File > New Scene** → Salve como `Assets/Scenes/GameScene.unity`

### 2. Configurar Build Settings

1. **File > Build Settings**
2. Adicione as 3 cenas na ordem:
   - `BootScene` (index 0)
   - `MenuScene` (index 1)
   - `GameScene` (index 2)

### 3. Configurar cada Cena

#### BootScene:
1. Crie um GameObject vazio chamado "BootLoader"
2. Adicione o script `BootLoader.cs`
3. No campo "Next Scene", coloque "MenuScene"

#### MenuScene:
1. Crie um GameObject vazio chamado "MenuUI"
2. Adicione o script `MenuUI.cs`
3. Crie os ScriptableObjects de classe (ver abaixo) e arraste para o array "Available Classes"

#### GameScene:
1. Crie um GameObject vazio chamado "GameSetup"
2. Adicione o script `GameSceneSetup.cs`
3. Arraste os ScriptableObjects de classe para o array "Class Data Array"
4. (Opcional) Crie e arraste EnemyData ScriptableObjects

### 4. Criar ScriptableObjects

No Project window, clique direito:
- **Create > Conquer Online > Class Data** → Crie 3: WarriorData, ArcherData, TaoistData
- **Create > Conquer Online > Skill Data** → Crie skills para cada classe
- **Create > Conquer Online > Enemy Data** → Crie dados de inimigos
- **Create > Conquer Online > Item Data** → Crie dados de itens

#### Configuração Sugerida - Warrior:
- className: "Warrior"
- baseHP: 150, baseMP: 30, baseATK: 15, baseDEF: 10
- baseMoveSpeed: 4.5, attackRange: 1.5
- classColor: Dourado (255, 200, 50)
- combatType: Melee
- Skills[0]: Superman (SelfBuff, cooldown 15s, duration 8s, attackBuffMultiplier 1.5)

#### Configuração Sugerida - Archer:
- className: "Archer"
- baseHP: 80, baseMP: 50, baseATK: 12, baseDEF: 5
- baseMoveSpeed: 6, attackRange: 6
- classColor: Verde (50, 200, 50)
- combatType: Ranged
- Skills[0]: Scatter (MultiProjectile, cooldown 8s, range 6, damageMultiplier 0.8)

#### Configuração Sugerida - Taoist:
- className: "Taoist"
- baseHP: 90, baseMP: 100, baseATK: 8, baseDEF: 6
- baseMoveSpeed: 4.5, attackRange: 7
- classColor: Vermelho (200, 50, 50)
- combatType: Magic
- Skills[0]: Fire Meteor (AreaOfEffect, cooldown 10s, areaRadius 3, damageMultiplier 1.5)

### 5. Tags e Layers

Certifique-se de que existem:
- Tag: "Player"
- Tag: "Enemy"

## Controles

| Ação | Comando |
|------|---------|
| Mover | Clique Esquerdo no chão |
| Pular | Ctrl + Clique Esquerdo |
| Atacar | Clique Esquerdo no inimigo |
| Selecionar Habilidade | Teclas 1, 2, 3 |
| Executar Habilidade | Botão Direito |
| Poção de Vida | Q |
| Poção de Mana | E |
| Pausar | Escape |

## Arquitetura

```
Core/          - Singleton, GameManager, GameEvents
Player/        - PlayerController, PlayerStats, SkillManager
Combat/        - CombatSystem, Damageable, Projectile
Enemies/       - EnemyAI, EnemySpawner, PlaceholderEnemyAI
Items/         - ItemWorld, InventoryManager
UI/            - HUDController, SkillBarUI, CombatLogUI, MenuUI, MinimapCamera
Systems/       - CameraFollow, CursorManager, SaveSystem, ExperienceManager, BootLoader
ScriptableObjects/ - ClassData, SkillData, EnemyData, ItemData
```

## Notas

- O MVP funciona 100% com sprites placeholder gerados programaticamente
- Não precisa de assets externos para rodar
- O sistema de habilidades usa seleção (1,2,3) + execução (botão direito)
- Inimigos placeholder são criados automaticamente se nenhum EnemyData for atribuído
- O HUD é criado programaticamente via HUDController
- Save/Load automático ao subir de nível
