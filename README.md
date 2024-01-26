# Énoncé - Partie 1 (semaine 1)

- [Énoncé - Partie 1 (semaine 1)](#énoncé---partie-1-semaine-1)
- [Délai de livraison](#délai-de-livraison)
- [Travail demandé](#travail-demandé)
  - [Diagramme de paquetage](#diagramme-de-paquetage)
  - [Diagramme de classes](#diagramme-de-classes)
  - [Organisation recommandée](#organisation-recommandée)
- [Critères d'évaluation](#critères-dévaluation)

# Délai de livraison
Votre travail est à rendre sur une branche **part1** et doit être fusionné à la branche principale lorsqu'il est terminé.  
La livraison est attendue à la fin du TP (sauf pour le groupe du lundi 22 janvier, qui pourra rendre le TP le vendredi 26 janvier à 12h).  
Un retard jusqu'à la fin du second TP est autorisé mais se verra attribué des pénalités (cf. [Critères d'évaluation](#critères-dévaluation)).  

# Travail demandé

Durant la première semaine, il vous est demandé de réaliser la première partie de cet exercice, concernant les bases d'Entity Framework :
- création d'une base de données avec une seule table,
- utilisation d'une entité et d'un contexte,
- stub d'une base de données,
- test en application console (get, add, update, delete).  

## Diagramme de paquetage
```mermaid
flowchart RL
TestStubEF -.-> StubbedContextLib -.-> DbContextLib -.-> Entities
```

## Diagramme de classes
```mermaid
classDiagram
class BookEntity {
    +/Id: long
    +/Title: string
    +/Auhtor: string
    +/Isbn: string
}

LibraryContext --> "*" BookEntity : BooksSet
LibraryContext <|-- StubbedContext
```

## Organisation recommandée
- Commencez par réaliser l'entité ```BookEntity``` dans la bibliothèque ```Entities```.
- Puis ajoutez la classe ```LibraryContext``` dans la bibliothèque ```DbContextLib```.
- Créez des données stubbées dans une classe fille ```StubbedContext``` dans une autre bibliothèque?
- Ajoutez une application Console consommant les bibliothèques précédentes, permettant :
  - d'accéder à tous les livres
  - de récupérer les livres dont le titre contient une certaine chaîne de caractères
  - de récupérer les livres dont le titre contient une certaine chaîne de caractères et triés par ordre alphabétique
  - d'ajouter un livre
  - de mettre à jour un livre (changer le titre par exemple)
  - de supprimer un livre
- Pour lancez l'application, n'oubliez pas de créer les migrations et la base de données.

 
# Critères d'évaluation

Pour être obtenir les points, vous devez faire valider vos aquis par l'enseignant à l'oral pendant les TP (ou si l'enseignant le propose, lors d'une évaluation écrite).  
  
Cette validation doit avoir lieu avant la fin du TP pour obtenir tous les points. Si la validation a lieu pendant le TP2, une pénalité de 50% est appliquée. Si elle a lieu pendant le TP3, une pénalité de 75% est appliquée. Par la suite, plus aucun point n'est attribué.       

**Légende**  
symbole | signification  
--- | --- 
☢️ | si ce critère n'est pas respecté => 0/20
🎬 |  évalué à la fin du TP   
🟢 | facile (lire la doc !)
🟡 | moyen (lire la doc !)
🔴 | difficile (lire la doc et demander de l'aide à l'enseignant)   
> Note :  
> Vous pouvez toujours demander de l'aide bien sûr. Mais les critères 🟢 et 🟡 sont réalisables avec l'aide rapidement (🟢) ou en lisant et relisant plus attentivement la doc (🟡)

**Critères**
niveau | description | coeff | pénalités TP2  
--- | --- | --- | --- |  
☢️ | Le dépôt doit être accessible par l'enseignant | ☢️ 
☢️ | un .gitignore doit exister au premier push | ☢️
🎬 | les *projets* et le test compilent | 5 | 50%  
🎬 | le test s'exécute sans bug | 7 | 50%  
🟢 | Bibliothèque de classes *Entities* et la classe ```BookEntity``` | 2 | 50%  
🟢 | Bibliothèque de classes *DbContextLib* et la classe ```LibraryContext``` | 3 | 50%  
🟡 | Bibliothèque de classe *StubbedContextLib* et la classe ```StubbedContext``` | 4 | 50%  
🟢 | Migration et Base de données | 1 | 50%  
🟢 | Test d'accès à tous les livres | 1 | 50%  
🟢 | Test d'accès à certains livres | 2 | 50%  
🟢 | Tri des livres via une requête | 1 | 50%  
🟡 | Ajout d'un livre | 4 | 50%  
🟡 | Modification d'un livre | 4 | 50%  
🟡 | Suppression d'un livre | 2 | 50%  
🟢 | mon dépôt possède un readme qui apporte quelque chose... | 3 | 50%  
🟢 | mon code est commenté | 1   | 50%  

