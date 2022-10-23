/* 
 * Copyright (C) 2021, Wilmer A.D.A <wilmer.delgadoalama09@gmail.com>
 * This file is part of Frog Engine.
 * Frog Engine is free software: you can redistribute it and/or modify it under the terms of the GNU General Public License
 * as published by the Free Software Foundation, either version 3 of the License, or(at your option) any later version.
 * 
 * Frog Engine is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY; without even the implied warranty
 * of MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.See the GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License along with OpenBound. If not, see http://www.gnu.org/licenses/.
 */

using EntityLayer;
using FrogEngine;

namespace EntityBusiness
{
    public class MergeEB
    {
        public MergeEL Blend(MergeEL mergeEL, int entity)
        {
            MergeFE mergeFE = new MergeFE();
            mergeEL = mergeFE.Blend(mergeEL, entity);
            return mergeEL;
        }
        public MergeEL Blend(MergeEL mergeEL)
        {
            MergeFE mergeFE = new MergeFE();
            mergeEL = mergeFE.Blend(mergeEL);
            return mergeEL;
        }
    }
}
