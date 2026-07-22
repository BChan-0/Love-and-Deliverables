# Overview

	HURCG: Love & Deliverables! (“HURCG”) is a visual novel and single-player dating simulator game. It was built entirely with the Unity Engine, with code written in Visual Studio Code [C#]. Artwork was primarily self-created on the free-to-use Pixilart and Pinetools webpages, with supplemental materials taken from free-to-use sources. The font, rainyhearts, was found on dafont.com.



# HURCG: Love & Deliverables!

# Art:
 	HURCG, as a dating simulator-style game, naturally needed to adopt a lighter art direction, so we chose pixel art as the primary visual style and pink as the foundation for color choices. The font, rainyhearts, was also found online to fit our intended aesthetic. The only game graphic that does not adopt the pixel art style is the title page’s four figures. The original intent was to use, with consent, the sprites of real consulting club board members. However, considering the short time frame, we deemed it unlikely and unnecessary. The four figures we decided to use are traced and modified from Doki Doki Literature Club’s original artwork. 
	Some UI elements, including the title page’s input field, were adopted from online game-making resource packs. Unfortunately, resource packs did not always accommodate our aspect ratios, color schemes, or other design needs. Thus, the vast majority of UI elements were hand-drawn using Pixilart. Most background images were normal photographs found from free-to-use sources that we pixilated using Pinetools. One background, namely the “Night Canaday” image, was created by Gemini from one reference image and a request to add internal light sources and show nighttime through the window. The original photo, the “Canaday” image, is of a prison cell and is the only source image that is not of Harvard’s campus. 


# Game Engine Platform:
	The original plan was for HURCG to be entirely hosted on webpages, using a series of buttons and scripts to make and connect a series of HTML pages. After speaking with a TF, we shifted course to Unity. Unity is indeed an immensely powerful tool that enabled much of the game’s current mechanics, and our game absolutely would not have been able to reach its current state in a more primitive HTML format, but the rarity of experienced peers and TFs meant that finding support for our project was immensely difficult. Attending office hours was unfruitful, as no TF available was familiar enough with Unity to answer our questions. Ultimately, we learned to use the platform through countless YouTube tutorials, online forums, and AI tools. 
	The primary issues we found with Unity were related to the difficulty of creating the player’s user interface. The first few days of the project were spent making the title page because Unity’s 2D layering and sorting would not collaborate with us. After days of working with hierarchies, sorting layers, 3D cameras, camera perspectives, raycasts, and all other settings, we were able to build a usable 2D game hierarchy that has served as the basis for all scenes in the game. Had we avoided the learning curve for Unity’s 2D layering mechanics, we could have polished the game into a much more impressive product. 
	Collaborating on a Unity project also necessitated learning to use Unity DevOps Version Control and its related repository functions. The project was, at first, locally housed on Bonnie Chan’s personal laptop. Much of the collaboration in our beginning stages was done over a shared Google Docs file. The Google Docs housed the story’s dialogue and story points, image boards for the game’s visual design, documentation to submit for progress checks, and miscellaneous ideation. After Thanksgiving break, we were able to set up Unity DevOps Version Control in person so that we could both modify the real files. The original Google Docs plans heavily influenced the game’s final architecture. For example, the distribution of Unity Scenes was determined by breakpoints in the dialogue and game phases first written within Google Docs. Anchoring is the function of linking one game element’s dimensions to another such that the game scales in a predictable manner as the user’s screen dimensions change. There is no comprehensive tutorial on anchoring objects online, or a tutorial that answers our needs, and while we have done our best to anchor each game element, there are some elements that we still do not know how to anchor. 

# Code:
	The programs behind HURCG were based on what Unity did not already have available. There are also dialogue management tools available online, but most are for purchase, and we judged that, for a CS50 project, it would be best to program the tools ourselves. 
 	The primary script of HURCG is named <DialogueManager.cs>. It is a custom program that makes up the bulk of our dialogue editor within Unity, including character names and speech, while supporting other programs such as scene changes, character sprite transitions, choice selection, affection scores, and day tracking. A visual novel, the categorical genre umbrella of games that include dating simulators, is primarily a large dialogue tree, so <DialogueManager.cs> contains the majority of our functions. Other core scripts are as follows:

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

	These programs were all designed to give us an efficient and user-friendly interface for inputting our dialogue, scene changes, and assets, and to support any other function that we needed. Admittedly, many of these scripts were written as we progressed through scenes and discovered new game mechanics that needed original scripts. As such, the smaller script files are written to fit into the primary scripts, with <DialogueManager.cs> only changing to house new definitions and adapt its Unity interface. Additionally, the <DialogueManager.cs> file is relatively bloated with functions that we, with more foresight, would have separated out into smaller scripts for organization. 
	There are also other scripts written for purposes unrelated to managing dialogue and game progression. <squishOnImpact.cs> and <dampenBounce.cs> are two scripts written exclusively for the input field animation on the title page. 
