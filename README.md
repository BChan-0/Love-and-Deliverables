# Overiew

	HURCG: Love & Deliverables! (“HURCG”) is a visual novel and single-player dating simulator game. It was built entirely with the Unity Engine, with code written in Visual Studio Code [C#]. Artwork was primarily self-created on the free Pixilart and Pinetools webpages, with supplemental materials taken from free-to-use sources. The font, rainyhearts, was found on dafont.com. 

	The primary objective of this project was to create a visual novel dating simulator game. However, in the process, we incidentally also created the basic infrastructure to make other visual novels. The primary project element remains the dating simulator game, with the infrastructure as only a secondary product. Thus, this report is divided into two segments: how to build other visual novels using the scripts and how to play the game. 



# HURCG: Love & Deliverables!

# Video Link: 
	https://www.youtube.com/watch?v=epm5SKgB7LU

# Concept:
 	HURCG (alias “Harvard Undergraduate Romance Consulting Group,” “HURCG: Love & Deliverables”) is a dating simulator-style game (i.e., Doki Doki Literature Club!, I Love You, Colonel Sanders!). The player takes the first-person perspective as a student starting their time at Harvard College, and as they meet other characters, they decide to apply for consulting clubs. Each consulting club is represented by student characters with traits adapted from their real-life counterparts. After a series of essay-writing, coffee chats, and mixers, the player will get an acceptance or rejection decision from each club. 

# Mechanics:
	The title page of the game drops down a text input field for the player to type a username. This username will serve as the name that other characters in the game refer to the player as, and will also be displayed when the player speaks. The [GO] button submits the name and forwards the player to the next Unity scene, where the visual novel begins. 


	Within the visual novel, the space bar controls progression. The dialogue moves as the player presses the space bar, and scene changes, character sprites, and day progression move with the dialogue. There are also choice events that occasionally appear in the dialogue. In choice events, choice buttons will appear on the screen, and dialogue will pause until the player clicks on a choice button with their mouse cursor. After selecting a choice, the choice will be recorded by the program, and the player is forwarded to the next relevant scene, which changes depending on the choice selected. 


	The affection counters, shown as “% Acceptance Chance,” display the individual “affection” scores as an indicator of how much effort the player has put into each club. Affection scores will change as the player continues with the story, and certain choices within choice events will lead to different outcomes. At the end of the game, the affection scores will be taken to determine the player’s game results. 

	The day counter, shown as “Day: ”, displays the player’s time progress in the game. Certain scenes are programmed to advance the day counter, and when the player reaches Day 7, displayed as “Day: 7/7,” the primary scene events end. The player is forwarded to the ending scenes, where the final scene is determined by the affection score function. 
	
	The game ends with letters from the clubs and the player character’s reaction to them. Once the screen fades to black, the scene changes to the credits page, where the player can view their final affection scores and admission results. The player can restart the game with the [Start New Game] button, with which all previous player data is erased. 
	


# Unity Engine Visual Novel Infrastructure

# Unity Program Scripts:
 	The primary script of HURCG is named <DialogueManager.cs>. It is a custom program that makes up the bulk of our dialogue editor within Unity, including character names and speech, while supporting other programs such as scene changes, character sprite transitions, choice selection, affection scores, and day tracking. The Dialogue Manager script must be housed as a component of a unique object in every scene that has story elements. Other core scripts are as follows:

<CharacterDisplayManager.cs>
Enables character sprite changes, entering/exiting animations, and emotion shifts. Housed in the Dialogue Manager UI.

<ChoiceHandler.cs>
 Controls the choice functions, including buttons and getting choice inputs. Housed in the ChoiceHandler object.

<DayAdvancer.cs>
Changes and displays time progression in the game. Housed in the DayAdvancer object.

<GameStateDisplay.cs>
Gets and displays character affection scores in the game. Housed in the GameStateDisplay object.

<PersistentEventSystem.cs>
Forces the EventSystem object to persist through scenes, enabling Unity functions (i.e., button clicks). Housed on the Event System object (Only exists on the first scene). 

<GameStateManager.cs> 
Tracks and reads affection scores, days, and choices transferred by other scripts into text files. Housed on one object in the build within the scene where game data begins being recorded.

<PlayerNameInput.cs>
Reads and stores the player’s name. Housed on one start button in the first scene or the scene where player names are input. 

<SceneFader.cs>
Transitions scenes such that a selected image fades in and out from the user screen during a switch of scenes. Housed in any persistent object or unique object within each scene that does not have a determined dialogue transition. 

<SceneSwitcher.cs>
Changes scenes through user action, not in dialogue. Housed in any persistent object or unique object within each scene that does not have a determined dialogue transition. 

<DeciscionMakerCode.cs>
Determines whether or not the user gets accepted to each of the consulting clubs based on the probability generated over the course of the game through the affection points. 

<ScoreScreenUI.cs>
Recalls the saved acceptances and rejections for the consulting clubs and displays them in the form of boxes and “x’s” on the score screen to show which clubs the user was accepted to.

<GameResetter.cs>
Resets the game information after the user finishes playing the game and clicks “new game.”

Disclaimer: As permitted for the final project, AI, more specifically, ChatGPT, was reasonably utilized during the creation and debugging of the above scripts.




# Using the Dialogue Manager Interface:
	The Inspector is the object viewing tool built into the Unity platform. When viewing the Inspector window of the object that has the Dialogue Manager assigned to it, the user can see UI Elements, Typing Settings, Background Settings, Choice System, and Dialogue Lines. The Choice System should always be assigned to the Choice Handler object, and UI Element settings should always be assigned to their respective objects in the UI. Typing Speed and Background Fade Speed can be changed based on preference within that scene.


	The Dialogue Lines section contains all elements of the dialogue progression within the scene. Text contains the text spoken by characters. Speaker contains the text used as the current speaking character’s name. Background contains the image sprite, and any change in assignment fades in and out of the background to transitions. Character sprite contains the character’s sprite. A change from an empty sprite to a sprite creates a slide-in animation, while a change from a sprite to an empty sprite results in an animation sliding out of the page. A change of sprite to sprite results in an instantaneous change. With Scene Management, the user can choose to transition to the next scene following the dialogue line entry. At the bottom of every line, the user can select which dialogue index is next, and if the day changes. To advance to the next hierarchical line, the user can use “-1” as the index. If there is a scene change, the next line’s index is irrelevant. 

	In the Choices segment of each dialogue line, the user can add choices to the event, each with their own text, next line, optional change of scene, and the option to change affection scores for any clubs. 

	Outside of the Dialogue Manager and objects that need to exist to house other scripts, the remaining components needed to build a visual novel game come from functions already included within Unity. 
