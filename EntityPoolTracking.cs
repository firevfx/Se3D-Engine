using System.Numerics;

public struct EntityPool
{
    public int[] ActiveIndices;
    public int ActiveCountCutoff;
    public int[] trackingActive;
    public int[] trackingFree;

    public EntityPool(int count)
    {
        ActiveIndices = new int[count];
        trackingActive = new int[count];;
        trackingFree = new int[count];;
        ActiveCountCutoff = 0;
        for(int i = 0; i < count; i++)
        {
            trackingFree[i] = i;
            //// -1 here is going to represent UNASSIGNED, rather than use int?[].
            ActiveIndices[i] = -1;
            trackingActive[i] = -1;
        }
    } 
}


public struct LevelEntityPool
{
    public EntityPool Pool;
    public LevelEntityPool(int count)
    {
        Pool = new EntityPool(count);
    }

    public void AddActiveSlot(int slotToAdd)
    {
        int cutoff = Pool.ActiveCountCutoff;
        Pool.ActiveIndices[cutoff] = slotToAdd;
        Pool.trackingActive[slotToAdd] = cutoff;
        Pool.ActiveCountCutoff++;
    }
    
    public void RemoveActiveSlot(int slotToRemove)
    {
       int lastSlot = Pool.ActiveIndices[Pool.ActiveCountCutoff-1];
       int slotToRemoveIndex = Pool.trackingActive[slotToRemove];
       Pool.ActiveIndices[slotToRemoveIndex] = lastSlot;
       Pool.trackingActive[lastSlot] = slotToRemoveIndex;
       Pool.ActiveCountCutoff--;
       Pool.trackingActive[slotToRemove] = -1; 

    }    
}


public struct TransientEntityPool
{
    public EntityPool Pool;
    public int[] DynFreeIndices;
    public int FreeCountCutoff;
    public TransientEntityPool(int count)
    {
        Pool = new EntityPool(count);
        DynFreeIndices = new int[count];
        FreeCountCutoff = count;

        for(int i = 0; i < count; i++)
        {
            DynFreeIndices[i] = i;
        }
    }

    public void RemoveFreeSlot(int slotToRemove)
    {
        int lastSlot = DynFreeIndices[FreeCountCutoff-1];
        int slotToRemoveIndex = Pool.trackingFree[slotToRemove];
        /// for now return out, but the plan is it to return -1 if this is the case or literally slotToRemove.
        /// So can pass it into AddActiveSlot, giving clear errors if no free slot is avalilable
        if(slotToRemoveIndex == -1) return; 
        DynFreeIndices[slotToRemoveIndex] = lastSlot;
        Pool.trackingFree[lastSlot] = slotToRemoveIndex;
        FreeCountCutoff--;

    }

    public void AddFreeSlot(int slotToAdd)
    {
        DynFreeIndices[FreeCountCutoff] = slotToAdd;
        Pool.trackingFree[slotToAdd] = FreeCountCutoff;
        FreeCountCutoff++;
    }

    public void RemoveActiveSlot(int slotToRemove)
    {
       int lastSlot = Pool.ActiveIndices[Pool.ActiveCountCutoff-1];
       int slotToRemoveIndex = Pool.trackingActive[slotToRemove];
       Pool.ActiveIndices[slotToRemoveIndex] = lastSlot;
       Pool.trackingActive[lastSlot] = slotToRemoveIndex;
       Pool.ActiveCountCutoff--;
       Pool.trackingActive[slotToRemove] = -1; 

    }

    public void AddActiveSlot(int slotToAdd)
    {
        if(slotToAdd > Pool.ActiveIndices.Length || slotToAdd < 0) return;
        int slotInd = Pool.ActiveCountCutoff;
        if(slotInd == Pool.ActiveIndices.Length-1) return; /// This means there is no free slot left so it will return out the method. 
        Pool.ActiveIndices[slotInd] = slotToAdd;
        Pool.trackingActive[slotToAdd] = slotInd;
        Pool.ActiveCountCutoff++;
    }

    public int FindFreeSlot()
    {
        /// Returns the slot here, and if its -1 (Aka it doesnt exist), keep it like this intentionally.
        /// If it returns -1 it will throw an error when this slot is used which is what I want
        if((FreeCountCutoff) == 0) return -1;
        return DynFreeIndices[FreeCountCutoff-1]; 
    }


}