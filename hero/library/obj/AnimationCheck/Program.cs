using System;
using library.Graphics;
using Microsoft.Xna.Framework;
var frame=(TextureRegion)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(TextureRegion));
var frames=new[]{frame,frame,frame};
var loop=new Animation(frames,10);
var sprite=new AnimatedSprite(loop);
void Check(int ms,int index,bool done=false){
sprite.Update(new GameTime(TimeSpan.Zero,TimeSpan.FromMilliseconds(ms)));
if(sprite.FrameIndex!=index || sprite.IsFinished!=done)throw new Exception();
}
Check(100,1);
sprite.Play(loop);
Check(300,1);
var once=new Animation(frames,10,false);
sprite.Play(once);
Check(200,2);
Check(100,2,true);
sprite.Play(once,true);
Check(0,0);
Console.WriteLine("OK");
