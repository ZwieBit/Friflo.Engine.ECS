// Copyright (c) Ullrich Praetz - https://github.com/friflo. All rights reserved.
// See LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

// ReSharper disable once CheckNamespace
namespace Friflo.Engine.ECS;

internal abstract class LinkRelationCommands
{
    internal abstract void ExecuteCommands(Playback playback);
    internal abstract void Clear();
}

internal sealed class LinkRelationCommands<T> : LinkRelationCommands where T : struct, ILinkRelation
{
    private          T[]    addRelations  = new T[4];
    private          int[]  addFrom       = new int[4];
    private          int    addCount;
    
    private          int[]  removeFrom    = new int[4];
    private          int[]  removeTo      = new int[4];
    private          int    removeCount;

    internal void Add(int fromEntityId, in T relation)
    {
        if (addCount == addFrom.Length) {
            Array.Resize(ref addFrom, addCount * 2);
            Array.Resize(ref addRelations, addCount * 2);
        }
        addFrom[addCount]      = fromEntityId;
        addRelations[addCount] = relation;
        addCount++;
    }

    internal void Remove(int fromEntityId, int toEntityId)
    {
        if (removeCount == removeFrom.Length) {
            Array.Resize(ref removeFrom, removeCount * 2);
            Array.Resize(ref removeTo, removeCount * 2);
        }
        removeFrom[removeCount] = fromEntityId;
        removeTo[removeCount]   = toEntityId;
        removeCount++;
    }

    internal override void ExecuteCommands(Playback playback)
    {
        for (int i = 0; i < removeCount; i++) {
            var entity = playback.store.GetEntityById(removeFrom[i]);
            var target = playback.store.GetEntityById(removeTo[i]);
            entity.RemoveRelation<T>(target);
        }
        for (int i = 0; i < addCount; i++) {
            playback.store.GetEntityById(addFrom[i]).AddRelation(addRelations[i]);
        }
    }

    internal override void Clear()
    {
        addCount    = 0;
        removeCount = 0;
        if (typeof(T).IsClass) { // Not actually possible since T : struct
            Array.Clear(addRelations, 0, addRelations.Length);
        } else {
            // Note: If T contains object references (managed types), we might also want to clear to avoid GC leaks
            Array.Clear(addRelations, 0, addRelations.Length);
        }
    }
}
