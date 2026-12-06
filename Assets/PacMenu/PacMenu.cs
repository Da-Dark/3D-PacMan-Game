using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Linq;

[DefaultExecutionOrder(100)]
public class PacMenu : MonoBehaviour {
 public PanelSettings panel;
 public AudioClip[] music, effects;
 GameManager game; UIDocument doc; VisualElement root, body; AudioSource audioSource;
 string helpFrom="main", screen="main", optionsFrom="main", quitFrom="main"; int theme, difficulty, startLevel, track, effect, round=1; float master=1, musicVolume=1, sfx=1, ghostSpeed=1, playerSpeed=1; bool playing, cleared;
 Dictionary<Movement,float> speeds=new Dictionary<Movement,float>(); Dictionary<GhostBehavior,float> durations=new Dictionary<GhostBehavior,float>();
 Color yellow=new Color(1,.85f,.1f), blue=new Color(.2f,.45f,1);
 void Start(){game=FindFirstObjectByType<GameManager>(); doc=GetComponent<UIDocument>(); root=doc.rootVisualElement; audioSource=gameObject.AddComponent<AudioSource>(); audioSource.loop=true; Load(); if(game!=null){foreach(var m in FindObjectsByType<Movement>(FindObjectsInactive.Include,FindObjectsSortMode.None)) speeds[m]=m.speed; foreach(var g in FindObjectsByType<GhostBehavior>(FindObjectsInactive.Include,FindObjectsSortMode.None)) durations[g]=g.duration; game.enabled=false;} Show("main");}
 void Load(){theme=PlayerPrefs.GetInt("pm.theme"); difficulty=PlayerPrefs.GetInt("pm.ai",1); startLevel=PlayerPrefs.GetInt("pm.level",1); track=PlayerPrefs.GetInt("pm.track"); effect=PlayerPrefs.GetInt("pm.effect"); master=PlayerPrefs.GetFloat("pm.master",1); musicVolume=PlayerPrefs.GetFloat("pm.music",1); sfx=PlayerPrefs.GetFloat("pm.sfx",1); ghostSpeed=PlayerPrefs.GetFloat("pm.gs",1); playerSpeed=PlayerPrefs.GetFloat("pm.ps",1);}
 void Save(){PlayerPrefs.SetInt("pm.theme",theme);PlayerPrefs.SetInt("pm.ai",difficulty);PlayerPrefs.SetInt("pm.level",startLevel);PlayerPrefs.SetInt("pm.track",track);PlayerPrefs.SetInt("pm.effect",effect);PlayerPrefs.SetFloat("pm.master",master);PlayerPrefs.SetFloat("pm.music",musicVolume);PlayerPrefs.SetFloat("pm.sfx",sfx);PlayerPrefs.SetFloat("pm.gs",ghostSpeed);PlayerPrefs.SetFloat("pm.ps",playerSpeed);PlayerPrefs.Save();}
 void Update(){if(game==null)return; if(playing && game.lives<=0 && screen=="hud"){Record();Show("death");} if(playing && screen=="hud"){bool empty=game.pellets!=null && game.pellets.Cast<Transform>().All(p=>!p.gameObject.activeSelf); if(empty&&!cleared)round++;cleared=empty; var hud=root.Q<Label>("hud");if(hud!=null)hud.text=$"SCORE {game.score:000000}     LIVES {game.lives}     ROUND {round}";} if(Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame){if(screen=="hud")Show("pause");else if(screen=="pause")Show("hud");}}
 void Record(){var scores=PlayerPrefs.GetString("pm.scores","").Split(',').Select(x=>int.TryParse(x,out int n)?n:0).ToList();scores.Add(game.score);PlayerPrefs.SetString("pm.scores",string.Join(",",scores.OrderByDescending(x=>x).Take(10)));PlayerPrefs.Save();}
 void Begin(){if(game==null){Show("missing");return;} game.CancelInvoke(); game.SendMessage("NewGame",SendMessageOptions.RequireReceiver); round=startLevel;cleared=false;playing=true;Apply();Show("hud");PlayMusic();}
 void Apply(){foreach(var p in speeds)if(p.Key!=null)p.Key.speed=p.Value*(p.Key.GetComponent<Pacman>()!=null?playerSpeed:ghostSpeed*(difficulty==0?.8f:difficulty==2?1.2f:1f))*(1+.05f*(startLevel-1));foreach(var p in durations)if(p.Key is GhostChase)p.Key.duration=p.Value*(difficulty==0?.6f:difficulty==2?1.5f:1f);AudioListener.volume=master;audioSource.volume=musicVolume;Save();}
 void PlayMusic(){if(music!=null&&track<music.Length&&music[track]!=null){audioSource.clip=music[track];audioSource.Play();}}
 void Preview(){if(effects!=null&&effect<effects.Length&&effects[effect]!=null)audioSource.PlayOneShot(effects[effect],sfx);}
 void Show(string s){screen=s;Time.timeScale=s=="hud"?1:0;root.Clear();root.style.flexGrow=1;root.style.backgroundColor=s=="hud"?Color.clear:new Color(0,0,0,s=="pause"||s=="quit"||s=="death"?.65f:1);root.style.alignItems=Align.Center;root.style.justifyContent=s=="hud"?Justify.FlexStart:Justify.Center;root.pickingMode=PickingMode.Ignore;body=new VisualElement();body.style.width=Length.Percent(s=="hud"?95:65);body.style.maxWidth=760;body.style.paddingTop=18;body.style.paddingBottom=18;body.style.paddingLeft=24;body.style.paddingRight=24;body.style.backgroundColor=new Color(.025f,.035f,.09f,.96f);Color accent=theme==1?Color.cyan:theme==2?new Color(1,.35f,.65f):blue;body.style.borderTopColor=body.style.borderBottomColor=body.style.borderLeftColor=body.style.borderRightColor=accent;body.style.borderTopWidth=body.style.borderBottomWidth=body.style.borderLeftWidth=body.style.borderRightWidth=3;root.Add(body);
 switch(s){case "main":Title("PAC-MAN");Label("●  ·  ·  ·  ·  ARCADE  ·  ·  ·  ·  ●");Btn("START GAME",Begin);Btn("OPTIONS",()=>{optionsFrom="main";Show("options");});Btn("SCOREBOARD",()=>Show("scores"));Btn("HOW TO PLAY",()=>{helpFrom=screen;Show("help");});Btn("QUIT",()=>{quitFrom="main";Show("quit");});break;
 case "options":Title("OPTIONS");Btn("CUSTOM / GAMEPLAY",()=>Show("custom"));Btn("AUDIO SETTINGS",()=>Show("audio"));Btn("HOW TO PLAY",()=>{helpFrom=screen;Show("help");});Btn("BACK",()=>Show(optionsFrom));break;
 case "hud":var h=Label("SCORE");h.name="hud";Btn("PAUSE  [ESC]",()=>Show("pause"));break;
 case "pause":Title("PAUSED");Btn("RESUME",()=>Show("hud"));Btn("OPTIONS",()=>{optionsFrom="pause";Show("ingame");});Btn("RESTART LEVEL",Begin);Btn("QUIT TO MENU",()=>{quitFrom="pause";Show("quit");});break;
 case "ingame":Title("OPTIONS");Slide("MASTER VOLUME",master,0,1,v=>master=v);Slide("SOUND EFFECTS",sfx,0,1,v=>sfx=v);Slide("MUSIC",musicVolume,0,1,v=>musicVolume=v);Btn("AUDIO SETTINGS",()=>Show("audio"));Btn("BACK",()=>Show("pause"));break;
 case "death":Title("GAME OVER");Label("FINAL SCORE: "+game.score);Label("ROUND: "+round);Btn("RETRY",Begin);Btn("MAIN MENU",()=>{playing=false;Show("main");});break;
 case "scores":Title("SCOREBOARD");var scores=PlayerPrefs.GetString("pm.scores","").Split(',');int i=1;foreach(var x in scores)if(x!="")Label($"{i++:00}     PLAYER     {x}");if(i==1)Label("No scores yet");Btn("BACK",()=>Show("main"));break;
 case "custom":Title("CUSTOM OPTIONS");Choice("THEME",new[]{"Classic","Neon","Pink"},theme,v=>theme=v);Choice("GHOST AI",new[]{"Easy","Normal","Hard"},difficulty,v=>difficulty=v);Choice("STARTING ROUND",new[]{"1","2","3","4","5"},startLevel-1,v=>startLevel=v+1);Slide("GHOST SPEED",ghostSpeed,.5f,1.5f,v=>ghostSpeed=v);Slide("PAC-MAN SPEED",playerSpeed,.5f,1.5f,v=>playerSpeed=v);Btn("BACK",()=>Show("options"));break;
 case "audio":Title("AUDIO SETTINGS");Choice("MUSIC",Names(music),track,v=>{track=v;PlayMusic();});Slide("MUSIC VOLUME",musicVolume,0,1,v=>musicVolume=v);Choice("SOUND SET",Names(effects),effect,v=>effect=v);Slide("SFX VOLUME",sfx,0,1,v=>sfx=v);Btn("PREVIEW SOUND",Preview);Btn("BACK",()=>Show(optionsFrom=="pause"?"ingame":"options"));break;
 case "help":Title("HOW TO PLAY");Label("WASD / ARROW KEYS — Move");Label("ESC — Pause / Resume");Label("Eat pellets and avoid ghosts.");Label("Power pellets let you chase ghosts.");Btn("BACK",()=>Show(helpFrom));break;
 case "quit":Title("QUIT GAME?");Label("Are you sure you want to quit?");Btn("YES, QUIT",()=>{playing=false;if(quitFrom=="pause")Show("main");else Application.Quit();});Btn("NO, GO BACK",()=>Show(quitFrom));break;
 case "missing":Title("GAME MANAGER NOT FOUND");Btn("BACK",()=>Show("main"));break;}}
 string[] Names(AudioClip[] clips){return clips==null||clips.Length==0?new[]{"No clips assigned"}:clips.Select(c=>c==null?"Unassigned":c.name).ToArray();}
 Label Label(string t){var l=new Label(t);l.style.color=Color.white;l.style.fontSize=20;l.style.unityTextAlign=TextAnchor.MiddleCenter;l.style.marginBottom=8;body.Add(l);return l;}
 void Title(string t){var l=Label(t);l.style.color=yellow;l.style.fontSize=38;l.style.unityFontStyleAndWeight=FontStyle.Bold;}
 void Btn(string t,System.Action a){var b=new Button(()=>{Preview();a();}){text=t};b.style.height=42;b.style.marginBottom=6;b.style.backgroundColor=new Color(.08f,.12f,.25f);b.style.color=yellow;b.style.fontSize=18;body.Add(b);}
 void Slide(string t,float v,float min,float max,System.Action<float> a){var l=Label(t+"  "+Mathf.RoundToInt(v*100)+"%");var slider=new Slider(min,max){value=v};slider.style.marginBottom=12;slider.RegisterValueChangedCallback(e=>{a(e.newValue);l.text=t+"  "+Mathf.RoundToInt(e.newValue*100)+"%";Apply();});body.Add(slider);}
 void Choice(string t,string[] values,int index,System.Action<int> a){Label(t);var d=new DropdownField(new List<string>(values),Mathf.Clamp(index,0,values.Length-1));d.RegisterValueChangedCallback(e=>{a(d.index);Apply();});body.Add(d);}
 void OnDestroy(){Time.timeScale=1;}
}
