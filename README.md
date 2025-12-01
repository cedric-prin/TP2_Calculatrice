# TP2_Calculatrice

Une application de calculatrice simple développée en C# avec Windows Forms.

## 📋 Description

Cette application est une calculatrice basique permettant d'effectuer les quatre opérations arithmétiques fondamentales :
- ➕ Addition
- ➖ Soustraction
- ✖️ Multiplication
- ➗ Division

L'interface affiche des images visuelles pour chaque opération effectuée, rendant l'utilisation plus intuitive.

## 🚀 Fonctionnalités

- **Opérations arithmétiques de base** : Addition, soustraction, multiplication et division
- **Interface graphique** : Application Windows Forms avec affichage visuel des opérations
- **Gestion des erreurs** : Support des nombres décimaux (float)
- **Bouton d'effacement** : Permet de réinitialiser tous les champs
- **Bouton d'arrêt** : Ferme l'application

## 🛠️ Technologies utilisées

- **C#** (.NET Framework 4.7.2)
- **Windows Forms**
- **Visual Studio**

## 📦 Prérequis

- Windows (7 ou supérieur)
- .NET Framework 4.7.2 ou supérieur
- Visual Studio 2017 ou supérieur (pour la compilation)

## 🔧 Installation

1. Clonez le dépôt :
```bash
git clone https://github.com/cedric-prin/TP2_Calculatrice.git
```

2. Ouvrez le fichier `TP2_Calculatrice.sln` dans Visual Studio

3. Compilez le projet (F6 ou Build > Build Solution)

4. Exécutez l'application (F5 ou Debug > Start Debugging)

## 📖 Utilisation

1. Entrez le premier nombre dans le champ `txt_nb1`
2. Entrez le deuxième nombre dans le champ `txt_nb2`
3. Cliquez sur l'opération souhaitée (Addition, Soustraction, Multiplication ou Division)
4. Le résultat s'affiche dans le champ `txt_nb3`
5. Une image visuelle de l'opération s'affiche pour confirmation

### Boutons disponibles

- **Addition** : Effectue l'addition des deux nombres
- **Soustraction** : Effectue la soustraction des deux nombres
- **Multiplication** : Effectue la multiplication des deux nombres
- **Division** : Effectue la division des deux nombres
- **Effacer** : Réinitialise tous les champs
- **Arrêter** : Ferme l'application

## 📁 Structure du projet

```
TP2_Calculatrice/
├── TP2_Calculatrice/
│   ├── Calculatrice.cs          # Logique principale de la calculatrice
│   ├── Calculatrice.Designer.cs # Design de l'interface
│   ├── Program.cs               # Point d'entrée de l'application
│   ├── Properties/              # Propriétés et ressources
│   └── bin/                     # Fichiers compilés
└── TP2_Calculatrice.sln         # Fichier solution Visual Studio
```

## 🎯 Fonctionnalités principales

### Calculatrice.cs

La classe principale contient :
- `initPicture()` : Initialise l'affichage des images d'opérations
- Gestionnaires d'événements pour chaque opération arithmétique
- Gestion des champs de texte pour les nombres et le résultat

## ⚠️ Notes importantes

- L'application utilise le type `float` pour les calculs, permettant de gérer les nombres décimaux
- La division par zéro n'est pas gérée dans la version actuelle (peut causer une exception)
- Les images d'opérations doivent être présentes dans le répertoire du projet

## 📝 Auteur

**Cédric Prin**

## 📄 Licence

Ce projet est un travail pratique éducatif.

